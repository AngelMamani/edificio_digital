using System.Text.Json;
using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Domain.Auditoria;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Reservas.PrioridadesReserva;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Reservas.Reservas;
using edificio_digital.Service.Auditoria.BitacoraAuditoria;
using edificio_digital.Service.Disponibilidad.HorarioReserva;
using Microsoft.Extensions.Logging;

namespace edificio_digital.Service.Reservas.Reservas;

// Casos de uso de reservas: delega reglas a Reserva y orquesta solicitante, ambiente y prioridad.
public class ReservaService(
    IReservaRepository reservaRepository,
    IReservaQueryRepository reservaQueryRepository,
    IReservaCommandRepository reservaCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository,
    IPrioridadReservaQueryRepository prioridadQueryRepository,
    IHorarioReservaConsultaService horarioReservaConsultaService,
    IBitacoraAuditoriaService bitacoraAuditoriaService,
    ILogger<ReservaService> logger) : IReservaService
{
    public async Task<IReadOnlyList<ReservaListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        Guid? dependenciaAmbienteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var estadoFiltro = string.IsNullOrWhiteSpace(estado)
            ? null
            : Reserva.NormalizarEstado(estado);

        var reservas = await reservaRepository.ListAsync(
            ambienteId, solicitanteId, dependenciaAmbienteId, estadoFiltro, desde, hasta, cancellationToken);

        return await EnriquecerListadoAsync(reservas, cancellationToken);
    }

    public async Task<ReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reserva = await reservaQueryRepository.GetByIdAsync(id, cancellationToken);
        return reserva is null ? null : ToDetailDto(reserva);
    }

    public async Task<ReservaOperationResultDto> CreateAsync(
        CrearReservaRequestDto request,
        Guid solicitanteId,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var refsError = await ValidarReferenciasAsync(
            request.AmbienteId, solicitanteId, request.DependenciaSolicitanteId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var ambiente = await ambienteQueryRepository.GetByIdAsync(request.AmbienteId, cancellationToken);
        if (ambiente is null || !ambiente.Publicable)
            return Fail("El ambiente no está disponible para reservas.");

        var prioridadAplicada = await ResolverPrioridadAplicadaAsync(solicitanteId, cancellationToken);

        var reserva = CrearEntidadDesdeRequest(Guid.NewGuid(), request, solicitanteId, prioridadAplicada);

        var validationError = reserva.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        var plazoError = ValidarPlazoReserva(reserva.FechaInicio, reserva.FechaFin);
        if (plazoError is not null)
            return Fail(plazoError);

        var horarioError = await horarioReservaConsultaService.ValidarReservaContraHorarioAsync(reserva, cancellationToken);
        if (horarioError is not null)
            return Fail(horarioError);

        var conflictoError = await ValidarSinConflictoAsync(reserva, cancellationToken: cancellationToken);
        if (conflictoError is not null)
            return Fail(conflictoError);

        await reservaCommandRepository.AddAsync(reserva, cancellationToken);

        await RegistrarBitacoraReservaAsync(
            reserva.Id,
            AuditoriaAcciones.Insertar,
            valoresAnteriores: null,
            valoresNuevos: new { reserva.Estado, reserva.AmbienteId, reserva.FechaInicio, reserva.FechaFin },
            auditoria,
            cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Reserva registrada correctamente.",
            ReservaId = reserva.Id
        };
    }

    public async Task<ReservaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await reservaQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Reserva no encontrada.");

        var refsError = await ValidarReferenciasAsync(
            request.AmbienteId, existing.SolicitanteId, request.DependenciaSolicitanteId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var reserva = CrearEntidadDesdeRequest(id, request, existing.SolicitanteId, existing.PrioridadAplicada);
        reserva.Estado = existing.Estado;

        var validationError = reserva.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        var plazoError = ValidarPlazoReserva(reserva.FechaInicio, reserva.FechaFin);
        if (plazoError is not null)
            return Fail(plazoError);

        var horarioError = await horarioReservaConsultaService.ValidarReservaContraHorarioAsync(reserva, cancellationToken);
        if (horarioError is not null)
            return Fail(horarioError);

        var conflictoError = await ValidarSinConflictoAsync(reserva, excluirReservaId: id, cancellationToken);
        if (conflictoError is not null)
            return Fail(conflictoError);

        await reservaCommandRepository.UpdateAsync(reserva, cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Reserva actualizada correctamente.",
            ReservaId = id
        };
    }

    public async Task<ReservaOperationResultDto> CambiarEstadoAdministradorAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existente = await reservaQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return Fail("Reserva no encontrada.");

        var estado = Reserva.NormalizarEstado(request.Estado);
        var estadoError = Reserva.ValidarEstadoValor(estado);
        if (estadoError is not null)
            return Fail(estadoError);

        var transicionError = ReservaTransicionesEstado.ValidarCambioAdministrador(existente.Estado, estado);
        if (transicionError is not null)
            return Fail(transicionError);

        await reservaCommandRepository.SetEstadoAsync(id, estado, cancellationToken);

        await RegistrarBitacoraReservaAsync(
            id,
            AuditoriaAcciones.Actualizar,
            valoresAnteriores: new { estado = existente.Estado },
            valoresNuevos: new { estado },
            auditoria,
            cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Estado de la reserva actualizado correctamente.",
            ReservaId = id
        };
    }

    public async Task<ReservaOperationResultDto> CancelarPorSolicitanteAsync(
        Guid id,
        Guid solicitanteId,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existente = await reservaQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return Fail("Reserva no encontrada.");

        if (existente.SolicitanteId != solicitanteId)
            return Fail("No puede cancelar una reserva de otro usuario.");

        var transicionError = ReservaTransicionesEstado.ValidarCancelacionSolicitante(existente.Estado);
        if (transicionError is not null)
            return Fail(transicionError);

        await reservaCommandRepository.SetEstadoAsync(id, ReservaEstados.Cancelada, cancellationToken);

        await RegistrarBitacoraReservaAsync(
            id,
            AuditoriaAcciones.Actualizar,
            valoresAnteriores: new { estado = existente.Estado },
            valoresNuevos: new { estado = ReservaEstados.Cancelada },
            auditoria,
            cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Reserva cancelada correctamente.",
            ReservaId = id
        };
    }

    public async Task<bool> PuedeGestionarReservaAsync(
        Guid reservaId,
        Guid? dependenciaAdminId,
        CancellationToken cancellationToken = default)
    {
        if (!dependenciaAdminId.HasValue)
            return true;

        var reserva = await reservaQueryRepository.GetByIdAsync(reservaId, cancellationToken);
        if (reserva is null)
            return false;

        var ambiente = await ambienteQueryRepository.GetByIdAsync(reserva.AmbienteId, cancellationToken);
        return ambiente is not null && ambiente.DependenciaId == dependenciaAdminId.Value;
    }

    private async Task<string?> ValidarSinConflictoAsync(
        Reserva reserva,
        Guid? excluirReservaId = null,
        CancellationToken cancellationToken = default)
    {
        var bloqueantes = await reservaRepository.ListBloqueantesEnRangoAsync(
            reserva.AmbienteId,
            reserva.FechaInicio,
            reserva.FechaFin,
            excluirReservaId,
            cancellationToken);

        var hayConflicto = bloqueantes.Any(b =>
            ReservaSolapamiento.EsConflicto(
                b,
                reserva.FechaInicio,
                reserva.FechaFin,
                reserva.HoraInicio,
                reserva.HoraFin,
                reserva.TipoFranja));

        return hayConflicto
            ? "El ambiente ya tiene una reserva en el horario solicitado."
            : null;
    }

    private async Task<IReadOnlyList<ReservaListItemDto>> EnriquecerListadoAsync(
        IReadOnlyList<Reserva> reservas,
        CancellationToken cancellationToken)
    {
        if (reservas.Count == 0)
            return [];

        var ambienteIds = reservas.Select(r => r.AmbienteId).Distinct().ToList();
        var solicitanteIds = reservas.Select(r => r.SolicitanteId).Distinct().ToList();

        var ambientes = new Dictionary<Guid, string>();
        foreach (var ambienteId in ambienteIds)
        {
            var ambiente = await ambienteQueryRepository.GetByIdAsync(ambienteId, cancellationToken);
            if (ambiente is not null)
                ambientes[ambienteId] = ambiente.Nombre;
        }

        var solicitantes = new Dictionary<Guid, (string Nombre, string Email)>();
        foreach (var usuarioId in solicitanteIds)
        {
            var usuario = await usuarioQueryRepository.GetByIdAsync(usuarioId, cancellationToken);
            if (usuario is not null)
                solicitantes[usuarioId] = (usuario.NombreCompleto, usuario.Email);
        }

        return reservas.Select(r =>
        {
            ambientes.TryGetValue(r.AmbienteId, out var ambienteNombre);
            solicitantes.TryGetValue(r.SolicitanteId, out var sol);
            return ToListItemDto(r, ambienteNombre ?? "—", sol.Nombre, sol.Email);
        }).ToList();
    }

    private static Reserva CrearEntidadDesdeRequest(
        Guid id,
        CrearReservaRequestDto request,
        Guid solicitanteId,
        int prioridadAplicada) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        SolicitanteId = solicitanteId,
        DependenciaSolicitanteId = request.DependenciaSolicitanteId,
        TipoReserva = Reserva.NormalizarTipoReserva(request.TipoReserva),
        FechaInicio = request.FechaInicio,
        FechaFin = request.FechaFin,
        HoraInicio = request.HoraInicio,
        HoraFin = request.HoraFin,
        TipoFranja = Reserva.NormalizarTipoFranja(request.TipoFranja),
        ReglaRecurrencia = string.IsNullOrWhiteSpace(request.ReglaRecurrencia)
            ? null
            : request.ReglaRecurrencia.Trim(),
        Estado = ReservaEstados.Pendiente,
        PrioridadAplicada = prioridadAplicada,
        Motivo = Reserva.NormalizarMotivo(request.Motivo)
    };

    private static Reserva CrearEntidadDesdeRequest(
        Guid id,
        ActualizarReservaRequestDto request,
        Guid solicitanteId,
        int prioridadAplicada) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        SolicitanteId = solicitanteId,
        DependenciaSolicitanteId = request.DependenciaSolicitanteId,
        TipoReserva = Reserva.NormalizarTipoReserva(request.TipoReserva),
        FechaInicio = request.FechaInicio,
        FechaFin = request.FechaFin,
        HoraInicio = request.HoraInicio,
        HoraFin = request.HoraFin,
        TipoFranja = Reserva.NormalizarTipoFranja(request.TipoFranja),
        ReglaRecurrencia = string.IsNullOrWhiteSpace(request.ReglaRecurrencia)
            ? null
            : request.ReglaRecurrencia.Trim(),
        Estado = ReservaEstados.Pendiente,
        PrioridadAplicada = prioridadAplicada,
        Motivo = Reserva.NormalizarMotivo(request.Motivo)
    };

    private static string? ValidarPlazoReserva(DateOnly fechaInicio, DateOnly fechaFin)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        return ReservaPlazos.ValidarRangoFechas(fechaInicio, fechaFin, hoy);
    }

    private async Task<string?> ValidarReferenciasAsync(
        Guid ambienteId,
        Guid solicitanteId,
        Guid? dependenciaSolicitanteId,
        CancellationToken cancellationToken)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(ambienteId, cancellationToken);
        if (ambiente is null)
            return "El ambiente no existe.";

        if (ambiente.Estado != AmbienteEstados.Activo)
            return "El ambiente no está activo.";

        if (await usuarioQueryRepository.GetByIdAsync(solicitanteId, cancellationToken) is null)
            return "El solicitante no existe.";

        if (dependenciaSolicitanteId is Guid dependenciaId)
        {
            var dependencia = await dependenciaQueryRepository.GetByIdAsync(dependenciaId, cancellationToken);
            if (dependencia is null)
                return "La dependencia solicitante no existe.";

            if (!dependencia.Activo)
                return "La dependencia solicitante no está activa.";
        }

        return null;
    }

    private async Task<int> ResolverPrioridadAplicadaAsync(
        Guid solicitanteId,
        CancellationToken cancellationToken)
    {
        var usuario = await usuarioQueryRepository.GetByIdAsync(solicitanteId, cancellationToken);
        if (usuario is null)
            return 0;

        var tipoNorm = PrioridadReserva.NormalizarTipoUsuario(usuario.Tipo);
        if (tipoNorm is null)
            return 0;

        var prioridad = await prioridadQueryRepository.GetActivaPorTipoUsuarioAsync(tipoNorm, cancellationToken);
        return prioridad?.NivelPrioridad ?? 0;
    }

    private static ReservaListItemDto ToListItemDto(
        Reserva r,
        string ambienteNombre,
        string solicitanteNombre,
        string solicitanteEmail) => new()
    {
        Id = r.Id,
        AmbienteId = r.AmbienteId,
        SolicitanteId = r.SolicitanteId,
        DependenciaSolicitanteId = r.DependenciaSolicitanteId,
        TipoReserva = r.TipoReserva,
        FechaInicio = r.FechaInicio,
        FechaFin = r.FechaFin,
        HoraInicio = r.HoraInicio,
        HoraFin = r.HoraFin,
        TipoFranja = r.TipoFranja,
        Estado = r.Estado,
        PrioridadAplicada = r.PrioridadAplicada,
        Motivo = r.Motivo,
        AmbienteNombre = ambienteNombre,
        SolicitanteNombre = solicitanteNombre,
        SolicitanteEmail = solicitanteEmail
    };

    private static ReservaDetailDto ToDetailDto(Reserva r) => new()
    {
        Id = r.Id,
        AmbienteId = r.AmbienteId,
        SolicitanteId = r.SolicitanteId,
        DependenciaSolicitanteId = r.DependenciaSolicitanteId,
        TipoReserva = r.TipoReserva,
        FechaInicio = r.FechaInicio,
        FechaFin = r.FechaFin,
        HoraInicio = r.HoraInicio,
        HoraFin = r.HoraFin,
        TipoFranja = r.TipoFranja,
        ReglaRecurrencia = r.ReglaRecurrencia,
        Estado = r.Estado,
        PrioridadAplicada = r.PrioridadAplicada,
        Motivo = r.Motivo
    };

    private async Task RegistrarBitacoraReservaAsync(
        Guid reservaId,
        string accion,
        object? valoresAnteriores,
        object? valoresNuevos,
        AuditoriaRegistroContexto? auditoria,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await bitacoraAuditoriaService.RegistrarAsync(new RegistrarBitacoraAuditoriaRequestDto
            {
                Tabla = AuditoriaTablas.Reservas,
                RegistroId = reservaId.ToString("D").ToLowerInvariant(),
                Accion = accion,
                ValoresAnterioresJson = valoresAnteriores is null
                    ? null
                    : JsonSerializer.Serialize(valoresAnteriores),
                ValoresNuevosJson = valoresNuevos is null
                    ? null
                    : JsonSerializer.Serialize(valoresNuevos),
                DireccionIp = auditoria?.DireccionIp,
                AgenteUsuario = auditoria?.AgenteUsuario,
                ActorUsuarioId = auditoria?.ActorUsuarioId
            }, cancellationToken);

            if (!result.IsSuccess)
                logger.LogWarning("Bitácora no registrada para reserva {ReservaId}: {Mensaje}", reservaId, result.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al registrar bitácora para reserva {ReservaId}", reservaId);
        }
    }

    private static ReservaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
