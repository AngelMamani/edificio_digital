using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Estructura.Sedes;
using edificio_digital.Models.Estructura.Dependencias;

namespace edificio_digital.Service.Estructura.Dependencias;

// Casos de uso de Dependencias: orquesta puertos y delega reglas a la entidad Dependencia.
public class DependenciaService(
    IDependenciaRepository dependenciaRepository,
    IDependenciaQueryRepository dependenciaQueryRepository,
    IDependenciaCommandRepository dependenciaCommandRepository,
    ISedeQueryRepository sedeQueryRepository) : IDependenciaService
{
    public async Task<IReadOnlyList<DependenciaListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var dependencias = await dependenciaRepository.ListAsync(sedeId, soloActivas, cancellationToken);
        var idsConAmbientes = await dependenciaQueryRepository.GetDependenciaIdsConAmbientesAsync(cancellationToken);
        return dependencias.Select(d => ToListItemDto(d, idsConAmbientes.Contains(d.Id))).ToList();
    }

    public async Task<DependenciaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dependencia = await dependenciaQueryRepository.GetByIdAsync(id, cancellationToken);
        return dependencia is null ? null : ToDetailDto(dependencia);
    }

    public async Task<DependenciaOperationResultDto> CreateAsync(
        CrearDependenciaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var sedeError = await ValidarSedeActivaAsync(request.SedeId, cancellationToken);
        if (sedeError is not null)
            return Fail(sedeError);

        var dependencia = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = dependencia.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await dependenciaQueryRepository.ExistsByCodigoEnSedeAsync(
                dependencia.SedeId, dependencia.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe una dependencia con ese código en la sede seleccionada.");

        await dependenciaCommandRepository.AddAsync(dependencia, cancellationToken);

        return new DependenciaOperationResultDto
        {
            IsSuccess = true,
            Message = "Dependencia creada correctamente.",
            DependenciaId = dependencia.Id
        };
    }

    public async Task<DependenciaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarDependenciaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await dependenciaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Dependencia no encontrada.");

        var sedeError = await ValidarSedeActivaAsync(request.SedeId, cancellationToken);
        if (sedeError is not null)
            return Fail(sedeError);

        var dependencia = CrearEntidadDesdeRequest(id, request);

        var validationError = dependencia.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await dependenciaQueryRepository.ExistsByCodigoEnSedeAsync(
                dependencia.SedeId, dependencia.Codigo, id, cancellationToken))
            return Fail("Ya existe otra dependencia con ese código en la sede seleccionada.");

        await dependenciaCommandRepository.UpdateAsync(dependencia, cancellationToken);

        return new DependenciaOperationResultDto
        {
            IsSuccess = true,
            Message = "Dependencia actualizada correctamente.",
            DependenciaId = id
        };
    }

    public async Task<DependenciaOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        CancellationToken cancellationToken = default)
    {
        if (await dependenciaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Dependencia no encontrada.");

        await dependenciaCommandRepository.SetActivoAsync(id, activo, cancellationToken);

        return new DependenciaOperationResultDto
        {
            IsSuccess = true,
            Message = activo ? "Dependencia activada correctamente." : "Dependencia desactivada correctamente.",
            DependenciaId = id
        };
    }

    public async Task<DependenciaOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (await dependenciaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Dependencia no encontrada.");

        if (await dependenciaQueryRepository.TieneAmbientesEnDependenciaAsync(id, cancellationToken))
            return Fail("No se puede eliminar: tiene ambientes registrados. Elimínelos primero.");

        try
        {
            await dependenciaCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (DependenciaConReferenciasException)
        {
            return Fail("No se puede eliminar: tiene referencias asociadas (usuarios, equipos, etc.).");
        }

        return new DependenciaOperationResultDto
        {
            IsSuccess = true,
            Message = "Dependencia eliminada.",
            DependenciaId = id
        };
    }

    private static Dependencia CrearEntidadDesdeRequest(Guid id, CrearDependenciaRequestDto request) => new()
    {
        Id = id,
        SedeId = request.SedeId,
        Codigo = Dependencia.NormalizarCodigo(request.Codigo),
        Nombre = Dependencia.NormalizarNombre(request.Nombre),
        Tipo = Dependencia.NormalizarTipo(request.Tipo),
        Activo = request.Activo
    };

    private static Dependencia CrearEntidadDesdeRequest(Guid id, ActualizarDependenciaRequestDto request) => new()
    {
        Id = id,
        SedeId = request.SedeId,
        Codigo = Dependencia.NormalizarCodigo(request.Codigo),
        Nombre = Dependencia.NormalizarNombre(request.Nombre),
        Tipo = Dependencia.NormalizarTipo(request.Tipo),
        Activo = request.Activo
    };

    private async Task<string?> ValidarSedeActivaAsync(Guid sedeId, CancellationToken cancellationToken)
    {
        var sede = await sedeQueryRepository.GetByIdAsync(sedeId, cancellationToken);
        if (sede is null)
            return "La sede seleccionada no existe.";

        if (!sede.Activo)
            return "La sede seleccionada no está activa.";

        return null;
    }

    private static DependenciaListItemDto ToListItemDto(Dependencia d, bool tieneAmbientes) => new()
    {
        Id = d.Id,
        SedeId = d.SedeId,
        Codigo = d.Codigo,
        Nombre = d.Nombre,
        Tipo = d.Tipo,
        Activo = d.Activo,
        TieneAmbientes = tieneAmbientes
    };

    private static DependenciaDetailDto ToDetailDto(Dependencia d) => new()
    {
        Id = d.Id,
        SedeId = d.SedeId,
        Codigo = d.Codigo,
        Nombre = d.Nombre,
        Tipo = d.Tipo,
        Activo = d.Activo
    };

    private static DependenciaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
