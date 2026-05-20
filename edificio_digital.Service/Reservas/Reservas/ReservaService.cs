using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Reservas.PrioridadesReserva;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Service.Reservas.Reservas;

// Casos de uso de reservas: delega reglas a Reserva y orquesta solicitante, ambiente y prioridad.
public class ReservaService(
    IReservaRepository reservaRepository,
    IReservaQueryRepository reservaQueryRepository,
    IReservaCommandRepository reservaCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository,
    IPrioridadReservaQueryRepository prioridadQueryRepository) : IReservaService
{
    public async Task<IReadOnlyList<ReservaListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var estadoFiltro = string.IsNullOrWhiteSpace(estado)
            ? null
            : Reserva.NormalizarEstado(estado);

        var reservas = await reservaRepository.ListAsync(
            ambienteId, solicitanteId, estadoFiltro, desde, hasta, cancellationToken);
        return reservas.Select(ToListItemDto).ToList();
    }

    public async Task<ReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reserva = await reservaQueryRepository.GetByIdAsync(id, cancellationToken);
        return reserva is null ? null : ToDetailDto(reserva);
    }

    public async Task<ReservaOperationResultDto> CreateAsync(
        CrearReservaRequestDto request,
        Guid solicitanteId,
        CancellationToken cancellationToken = default)
    {
        var refsError = await ValidarReferenciasAsync(
            request.AmbienteId, solicitanteId, request.DependenciaSolicitanteId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var prioridadAplicada = await ResolverPrioridadAplicadaAsync(solicitanteId, cancellationToken);

        var reserva = CrearEntidadDesdeRequest(Guid.NewGuid(), request, solicitanteId, prioridadAplicada);

        var validationError = reserva.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await reservaCommandRepository.AddAsync(reserva, cancellationToken);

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

        await reservaCommandRepository.UpdateAsync(reserva, cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Reserva actualizada correctamente.",
            ReservaId = id
        };
    }

    public async Task<ReservaOperationResultDto> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await reservaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Reserva no encontrada.");

        var estado = Reserva.NormalizarEstado(request.Estado);
        var estadoError = Reserva.ValidarEstadoValor(estado);
        if (estadoError is not null)
            return Fail(estadoError);

        await reservaCommandRepository.SetEstadoAsync(id, estado, cancellationToken);

        return new ReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Estado de la reserva actualizado correctamente.",
            ReservaId = id
        };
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

    private static ReservaListItemDto ToListItemDto(Reserva r) => new()
    {
        Id = r.Id,
        AmbienteId = r.AmbienteId,
        SolicitanteId = r.SolicitanteId,
        DependenciaSolicitanteId = r.DependenciaSolicitanteId,
        TipoReserva = r.TipoReserva,
        FechaInicio = r.FechaInicio,
        FechaFin = r.FechaFin,
        TipoFranja = r.TipoFranja,
        Estado = r.Estado,
        PrioridadAplicada = r.PrioridadAplicada,
        Motivo = r.Motivo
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

    private static ReservaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
