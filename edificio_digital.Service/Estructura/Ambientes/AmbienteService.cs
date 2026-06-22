using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Common;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento;
using edificio_digital.Models.Domain.Estructura.TiposAmbiente;
using edificio_digital.Models.Domain.Estructura.TiposEquipo;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Service.Auditoria;
using edificio_digital.Service.Disponibilidad.DisponibilidadesAmbiente;

namespace edificio_digital.Service.Estructura.Ambientes;

// Casos de uso de Ambientes: orquesta puertos y delega reglas a la entidad Ambiente.
public class AmbienteService(
    IAmbienteRepository ambienteRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IAmbienteCommandRepository ambienteCommandRepository,
    IPisoQueryRepository pisoQueryRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository,
    ITipoAmbienteQueryRepository tipoAmbienteQueryRepository,
    ITipoEquipoRepository tipoEquipoRepository,
    ITipoEquipoQueryRepository tipoEquipoQueryRepository,
    IAmbienteEquipamientoRepository ambienteEquipamientoRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IDisponibilidadAmbienteService disponibilidadAmbienteService) : IAmbienteService
{
    public async Task<IReadOnlyList<AmbienteListItemDto>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default)
    {
        var ambientes = await ambienteRepository.ListAsync(pisoId, dependenciaId, soloPublicables, cancellationToken);
        var idsConReservas = await ambienteQueryRepository.GetAmbienteIdsConReservasAsync(cancellationToken);
        var ubicaciones = await CargarUbicacionesPorPisoAsync(ambientes, cancellationToken);

        return ambientes
            .Select(a =>
            {
                ubicaciones.TryGetValue(a.PisoId, out var ubicacion);
                return ToListItemDto(a, idsConReservas.Contains(a.Id), ubicacion.Numero, ubicacion.EdificioEtiqueta);
            })
            .ToList();
    }

    public async Task<AmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(id, cancellationToken);
        if (ambiente is null)
            return null;

        var (numero, edificioEtiqueta) = await ResolverUbicacionPisoAsync(ambiente.PisoId, cancellationToken);
        var equipamiento = await CargarEquipamientoDetalleAsync(ambiente.Id, cancellationToken);
        var trazabilidad = await AuditoriaTrazabilidadMapper.ToDtoAsync(ambiente, usuarioQueryRepository, cancellationToken);
        return ToDetailDto(ambiente, numero, edificioEtiqueta, equipamiento, trazabilidad);
    }

    public async Task<AmbienteOperationResultDto> CreateAsync(
        CrearAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var pisoError = await ValidarPisoActivoAsync(request.PisoId, cancellationToken);
        if (pisoError is not null)
            return Fail(pisoError);

        var dependenciaError = await ValidarDependenciaActivaAsync(request.DependenciaId, cancellationToken);
        if (dependenciaError is not null)
            return Fail(dependenciaError);

        var ambiente = CrearEntidadDesdeRequest(Guid.NewGuid(), request);
        RegistroAuditableAplicar.MarcarCreacion(ambiente, auditoria);

        var validationError = ambiente.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        var tipoError = await ValidarTipoActivoAsync(ambiente.Tipo, cancellationToken);
        if (tipoError is not null)
            return Fail(tipoError);

        if (await ambienteQueryRepository.ExistsByCodigoEnPisoAsync(
                ambiente.PisoId, ambiente.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un ambiente con ese código en el piso seleccionado.");

        var equipamientoError = await ValidarYSerializarEquipamientoAsync(
            ambiente.Id, request.Equipamiento, cancellationToken);
        if (equipamientoError.Error is not null)
            return Fail(equipamientoError.Error);

        await ambienteCommandRepository.AddAsync(ambiente, cancellationToken);
        await ambienteEquipamientoRepository.ReplaceForAmbienteAsync(
            ambiente.Id, equipamientoError.Lineas!, cancellationToken);

        await VincularHorarioSiReservableAsync(ambiente, cancellationToken);

        return new AmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Ambiente creado correctamente.",
            AmbienteId = ambiente.Id
        };
    }

    public async Task<AmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await ambienteQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Ambiente no encontrado.");

        var pisoError = await ValidarPisoActivoAsync(request.PisoId, cancellationToken);
        if (pisoError is not null)
            return Fail(pisoError);

        var dependenciaError = await ValidarDependenciaActivaAsync(request.DependenciaId, cancellationToken);
        if (dependenciaError is not null)
            return Fail(dependenciaError);

        var ambiente = CrearEntidadDesdeRequest(id, request);
        RegistroAuditableAplicar.PreservarCreacion(ambiente, existing);
        RegistroAuditableAplicar.MarcarModificacion(ambiente, auditoria);

        var validationError = ambiente.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        var tipoError = await ValidarTipoActivoAsync(ambiente.Tipo, cancellationToken);
        if (tipoError is not null)
            return Fail(tipoError);

        if (await ambienteQueryRepository.ExistsByCodigoEnPisoAsync(
                ambiente.PisoId, ambiente.Codigo, id, cancellationToken))
            return Fail("Ya existe otro ambiente con ese código en el piso seleccionado.");

        var equipamientoError = await ValidarYSerializarEquipamientoAsync(
            id, request.Equipamiento, cancellationToken);
        if (equipamientoError.Error is not null)
            return Fail(equipamientoError.Error);

        await ambienteCommandRepository.UpdateAsync(ambiente, cancellationToken);
        await ambienteEquipamientoRepository.ReplaceForAmbienteAsync(
            id, equipamientoError.Lineas!, cancellationToken);

        await VincularHorarioSiReservableAsync(ambiente, cancellationToken);

        return new AmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Ambiente actualizado correctamente.",
            AmbienteId = id
        };
    }

    public async Task<AmbienteOperationResultDto> SetEstadoAsync(
        Guid id,
        string estado,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await ambienteQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Ambiente no encontrado.");

        var estadoNormalizado = Ambiente.NormalizarEstado(estado);
        var estadoError = Ambiente.ValidarEstadoValor(estadoNormalizado);
        if (estadoError is not null)
            return Fail(estadoError);

        var ambiente = new Ambiente
        {
            Id = id,
            PisoId = existing.PisoId,
            DependenciaId = existing.DependenciaId,
            Codigo = existing.Codigo,
            Nombre = existing.Nombre,
            Tipo = existing.Tipo,
            AforoMaximo = existing.AforoMaximo,
            Estado = estadoNormalizado,
            Publicable = existing.Publicable,
            Observacion = existing.Observacion
        };
        RegistroAuditableAplicar.PreservarCreacion(ambiente, existing);
        RegistroAuditableAplicar.MarcarModificacion(ambiente, auditoria);

        await ambienteCommandRepository.UpdateAsync(ambiente, cancellationToken);

        return new AmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Estado del ambiente actualizado correctamente.",
            AmbienteId = id
        };
    }

    public async Task<AmbienteOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (await ambienteQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Ambiente no encontrado.");

        if (await ambienteQueryRepository.TieneReservasEnAmbienteAsync(id, cancellationToken))
            return Fail("No se puede eliminar: tiene reservas registradas.");

        try
        {
            await ambienteCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (AmbienteConReferenciasException)
        {
            return Fail("No se puede eliminar: tiene referencias asociadas (bloqueos, equipos, etc.).");
        }

        return new AmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Ambiente eliminado.",
            AmbienteId = id
        };
    }

    private static Ambiente CrearEntidadDesdeRequest(Guid id, CrearAmbienteRequestDto request) => new()
    {
        Id = id,
        PisoId = request.PisoId,
        DependenciaId = request.DependenciaId,
        Codigo = Ambiente.NormalizarCodigo(request.Codigo),
        Nombre = Ambiente.NormalizarNombre(request.Nombre),
        Tipo = Ambiente.NormalizarTipo(request.Tipo),
        AforoMaximo = request.AforoMaximo,
        Estado = Ambiente.NormalizarEstado(request.Estado),
        Publicable = request.Publicable,
        Observacion = Ambiente.NormalizarObservacion(request.Observacion)
    };

    private static Ambiente CrearEntidadDesdeRequest(Guid id, ActualizarAmbienteRequestDto request) => new()
    {
        Id = id,
        PisoId = request.PisoId,
        DependenciaId = request.DependenciaId,
        Codigo = Ambiente.NormalizarCodigo(request.Codigo),
        Nombre = Ambiente.NormalizarNombre(request.Nombre),
        Tipo = Ambiente.NormalizarTipo(request.Tipo),
        AforoMaximo = request.AforoMaximo,
        Estado = Ambiente.NormalizarEstado(request.Estado),
        Publicable = request.Publicable,
        Observacion = Ambiente.NormalizarObservacion(request.Observacion)
    };

    private async Task<string?> ValidarPisoActivoAsync(Guid pisoId, CancellationToken cancellationToken)
    {
        var piso = await pisoQueryRepository.GetByIdAsync(pisoId, cancellationToken);
        if (piso is null)
            return "El piso seleccionado no existe.";

        if (!piso.Activo)
            return "El piso seleccionado no está activo.";

        return null;
    }

    private async Task<string?> ValidarDependenciaActivaAsync(Guid dependenciaId, CancellationToken cancellationToken)
    {
        var dependencia = await dependenciaQueryRepository.GetByIdAsync(dependenciaId, cancellationToken);
        if (dependencia is null)
            return "La dependencia seleccionada no existe.";

        if (!dependencia.Activo)
            return "La dependencia seleccionada no está activa.";

        return null;
    }

    private async Task<string?> ValidarTipoActivoAsync(string tipo, CancellationToken cancellationToken)
    {
        var codigo = Ambiente.NormalizarTipo(tipo);
        if (!await tipoAmbienteQueryRepository.ExistsByCodigoAsync(codigo, cancellationToken: cancellationToken))
            return $"El tipo '{codigo}' no existe en el catálogo.";

        return null;
    }

    private async Task<(string? Error, IReadOnlyList<AmbienteEquipamientoLinea>? Lineas)> ValidarYSerializarEquipamientoAsync(
        Guid ambienteId,
        IReadOnlyList<AmbienteEquipamientoLineaRequestDto>? items,
        CancellationToken cancellationToken)
    {
        if (items is null || items.Count == 0)
            return (null, []);

        var ids = items.Select(x => x.TipoEquipoId).ToList();
        if (ids.Distinct().Count() != ids.Count)
            return ("No se puede repetir el mismo tipo de equipamiento.", null);

        var lineas = new List<AmbienteEquipamientoLinea>();
        foreach (var item in items)
        {
            if (await tipoEquipoQueryRepository.GetByIdAsync(item.TipoEquipoId, cancellationToken) is null)
                return ("Uno de los tipos de equipamiento no existe en el catálogo.", null);

            var linea = new AmbienteEquipamientoLinea
            {
                AmbienteId = ambienteId,
                TipoEquipoId = item.TipoEquipoId,
                Cantidad = item.Cantidad
            };

            var lineaError = linea.Validar();
            if (lineaError is not null)
                return (lineaError, null);

            lineas.Add(linea);
        }

        return (null, lineas);
    }

    private async Task<List<AmbienteEquipamientoItemDto>> CargarEquipamientoDetalleAsync(
        Guid ambienteId,
        CancellationToken cancellationToken)
    {
        var lineas = await ambienteEquipamientoRepository.ListByAmbienteAsync(ambienteId, cancellationToken);
        if (lineas.Count == 0)
            return [];

        var tipos = (await tipoEquipoRepository.ListAsync(cancellationToken))
            .ToDictionary(t => t.Id);

        return lineas
            .Select(l =>
            {
                tipos.TryGetValue(l.TipoEquipoId, out var tipo);
                return new AmbienteEquipamientoItemDto
                {
                    TipoEquipoId = l.TipoEquipoId,
                    TipoEquipoCodigo = tipo?.Codigo ?? string.Empty,
                    TipoEquipoNombre = tipo?.Nombre ?? string.Empty,
                    Cantidad = l.Cantidad
                };
            })
            .ToList();
    }

    private async Task<Dictionary<Guid, (int Numero, string EdificioEtiqueta)>> CargarUbicacionesPorPisoAsync(
        IReadOnlyList<Ambiente> ambientes,
        CancellationToken cancellationToken)
    {
        var resultado = new Dictionary<Guid, (int Numero, string EdificioEtiqueta)>();
        foreach (var pisoId in ambientes.Select(a => a.PisoId).Distinct())
        {
            var ubicacion = await ResolverUbicacionPisoAsync(pisoId, cancellationToken);
            resultado[pisoId] = ubicacion;
        }

        return resultado;
    }

    private async Task<(int Numero, string EdificioEtiqueta)> ResolverUbicacionPisoAsync(
        Guid pisoId,
        CancellationToken cancellationToken)
    {
        var piso = await pisoQueryRepository.GetByIdAsync(pisoId, cancellationToken);
        if (piso is null)
            return (0, "—");

        var edificio = await edificioQueryRepository.GetByIdAsync(piso.EdificioId, cancellationToken);
        var edificioEtiqueta = edificio is null
            ? "—"
            : EstructuraDisplayLabels.Edificio(edificio.Codigo, edificio.Nombre);
        return (piso.Numero, edificioEtiqueta);
    }

    private static AmbienteListItemDto ToListItemDto(
        Ambiente a,
        bool tieneReservas,
        int pisoNumero,
        string edificioEtiqueta) => new()
    {
        Id = a.Id,
        PisoId = a.PisoId,
        PisoNumero = pisoNumero,
        EdificioEtiqueta = edificioEtiqueta,
        DependenciaId = a.DependenciaId,
        Codigo = a.Codigo,
        Nombre = a.Nombre,
        Tipo = a.Tipo,
        AforoMaximo = a.AforoMaximo,
        Estado = a.Estado,
        Publicable = a.Publicable,
        TieneReservas = tieneReservas
    };

    private static AmbienteDetailDto ToDetailDto(
        Ambiente a,
        int pisoNumero,
        string edificioEtiqueta,
        List<AmbienteEquipamientoItemDto> equipamiento,
        AuditoriaTrazabilidadDto trazabilidad) => new()
    {
        Id = a.Id,
        PisoId = a.PisoId,
        PisoNumero = pisoNumero,
        EdificioEtiqueta = edificioEtiqueta,
        DependenciaId = a.DependenciaId,
        Codigo = a.Codigo,
        Nombre = a.Nombre,
        Tipo = a.Tipo,
        AforoMaximo = a.AforoMaximo,
        Estado = a.Estado,
        Publicable = a.Publicable,
        Observacion = a.Observacion,
        Equipamiento = equipamiento,
        Trazabilidad = trazabilidad
    };

    private async Task VincularHorarioSiReservableAsync(Ambiente ambiente, CancellationToken cancellationToken)
    {
        if (!ambiente.Publicable || ambiente.Estado != AmbienteEstados.Activo)
            return;

        await disponibilidadAmbienteService.VincularFranjasCatalogoAsync(ambiente.Id, cancellationToken);
    }

    private static AmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
