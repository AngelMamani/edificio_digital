using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Service.Estructura.Ambientes;

// Casos de uso de Ambientes: orquesta puertos y delega reglas a la entidad Ambiente.
public class AmbienteService(
    IAmbienteRepository ambienteRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IAmbienteCommandRepository ambienteCommandRepository,
    IPisoQueryRepository pisoQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository) : IAmbienteService
{
    public async Task<IReadOnlyList<AmbienteListItemDto>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default)
    {
        var ambientes = await ambienteRepository.ListAsync(pisoId, dependenciaId, soloPublicables, cancellationToken);
        return ambientes.Select(ToListItemDto).ToList();
    }

    public async Task<AmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(id, cancellationToken);
        return ambiente is null ? null : ToDetailDto(ambiente);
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

    private static AmbienteListItemDto ToListItemDto(Ambiente a) => new()
    {
        Id = a.Id,
        PisoId = a.PisoId,
        DependenciaId = a.DependenciaId,
        Codigo = a.Codigo,
        Nombre = a.Nombre,
        Tipo = a.Tipo,
        AforoMaximo = a.AforoMaximo,
        Estado = a.Estado,
        Publicable = a.Publicable
    };

    private static AmbienteDetailDto ToDetailDto(Ambiente a) => new()
    {
        Id = a.Id,
        PisoId = a.PisoId,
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
