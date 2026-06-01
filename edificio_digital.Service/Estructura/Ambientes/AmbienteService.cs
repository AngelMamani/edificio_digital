using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Service.Estructura.Ambientes;

// Casos de uso de Ambientes: orquesta puertos y delega reglas a la entidad Ambiente.
public class AmbienteService(
    IAmbienteRepository ambienteRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IAmbienteCommandRepository ambienteCommandRepository,
    IPisoQueryRepository pisoQueryRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository) : IAmbienteService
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
        return ToDetailDto(ambiente, numero, edificioEtiqueta);
    }

    public async Task<AmbienteOperationResultDto> CreateAsync(
        CrearAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var pisoError = await ValidarPisoActivoAsync(request.PisoId, cancellationToken);
        if (pisoError is not null)
            return Fail(pisoError);

        var dependenciaError = await ValidarDependenciaActivaAsync(request.DependenciaId, cancellationToken);
        if (dependenciaError is not null)
            return Fail(dependenciaError);

        var ambiente = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = ambiente.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await ambienteQueryRepository.ExistsByCodigoEnPisoAsync(
                ambiente.PisoId, ambiente.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un ambiente con ese código en el piso seleccionado.");

        await ambienteCommandRepository.AddAsync(ambiente, cancellationToken);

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
        CancellationToken cancellationToken = default)
    {
        if (await ambienteQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Ambiente no encontrado.");

        var pisoError = await ValidarPisoActivoAsync(request.PisoId, cancellationToken);
        if (pisoError is not null)
            return Fail(pisoError);

        var dependenciaError = await ValidarDependenciaActivaAsync(request.DependenciaId, cancellationToken);
        if (dependenciaError is not null)
            return Fail(dependenciaError);

        var ambiente = CrearEntidadDesdeRequest(id, request);

        var validationError = ambiente.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await ambienteQueryRepository.ExistsByCodigoEnPisoAsync(
                ambiente.PisoId, ambiente.Codigo, id, cancellationToken))
            return Fail("Ya existe otro ambiente con ese código en el piso seleccionado.");

        await ambienteCommandRepository.UpdateAsync(ambiente, cancellationToken);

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
        CancellationToken cancellationToken = default)
    {
        if (await ambienteQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Ambiente no encontrado.");

        var estadoNormalizado = Ambiente.NormalizarEstado(estado);
        var estadoError = Ambiente.ValidarEstadoValor(estadoNormalizado);
        if (estadoError is not null)
            return Fail(estadoError);

        await ambienteCommandRepository.SetEstadoAsync(id, estadoNormalizado, cancellationToken);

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
        var edificioEtiqueta = edificio is null ? "—" : $"{edificio.Codigo} · {edificio.Nombre}";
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
        Observacion = a.Observacion
    };

    private static AmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
