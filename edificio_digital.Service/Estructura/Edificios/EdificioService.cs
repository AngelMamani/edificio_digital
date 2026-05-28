using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Sedes;
using edificio_digital.Models.Estructura.Edificios;

namespace edificio_digital.Service.Estructura.Edificios;

// Casos de uso de Edificios: valida sede activa, unicidad de código por sede y delega a puertos.
public class EdificioService(
    IEdificioRepository edificioRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IEdificioCommandRepository edificioCommandRepository,
    ISedeQueryRepository sedeQueryRepository) : IEdificioService
{
    // Lista edificios y mapea a DTO de fila.
    public async Task<IReadOnlyList<EdificioListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var edificios = await edificioRepository.ListAsync(sedeId, soloActivos, cancellationToken);
        var edificioIdsConPisos = await edificioQueryRepository.GetEdificioIdsConPisosAsync(cancellationToken);
        return edificios.Select(e => ToListItemDto(e, edificioIdsConPisos.Contains(e.Id))).ToList();
    }

    // Detalle por id.
    public async Task<EdificioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var edificio = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        return edificio is null ? null : ToDetailDto(edificio);
    }

    // Alta de edificio con validación de sede y código único en la sede.
    public async Task<EdificioOperationResultDto> CreateAsync(
        CrearEdificioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var sedeError = await ValidarSedeActivaAsync(request.SedeId, cancellationToken);
        if (sedeError is not null)
            return Fail(sedeError);

        var edificio = new Edificio
        {
            Id = Guid.NewGuid(),
            SedeId = request.SedeId,
            Codigo = Edificio.NormalizarCodigo(request.Codigo),
            Nombre = Edificio.NormalizarNombre(request.Nombre),
            Activo = request.Activo
        };

        var validationError = edificio.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await edificioQueryRepository.ExistsByCodigoEnSedeAsync(
                edificio.SedeId, edificio.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un edificio con ese código en la sede seleccionada.");

        await edificioCommandRepository.AddAsync(edificio, cancellationToken);

        return new EdificioOperationResultDto
        {
            IsSuccess = true,
            Message = "Edificio creado correctamente.",
            EdificioId = edificio.Id
        };
    }

    // Actualización de edificio existente.
    public async Task<EdificioOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarEdificioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Edificio no encontrado.");

        var sedeError = await ValidarSedeActivaAsync(request.SedeId, cancellationToken);
        if (sedeError is not null)
            return Fail(sedeError);

        var edificio = new Edificio
        {
            Id = id,
            SedeId = request.SedeId,
            Codigo = Edificio.NormalizarCodigo(request.Codigo),
            Nombre = Edificio.NormalizarNombre(request.Nombre),
            Activo = request.Activo
        };

        var validationError = edificio.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await edificioQueryRepository.ExistsByCodigoEnSedeAsync(
                edificio.SedeId, edificio.Codigo, id, cancellationToken))
            return Fail("Ya existe otro edificio con ese código en la sede seleccionada.");

        await edificioCommandRepository.UpdateAsync(edificio, cancellationToken);

        return new EdificioOperationResultDto
        {
            IsSuccess = true,
            Message = "Edificio actualizado correctamente.",
            EdificioId = id
        };
    }

    // Cambia solo el flag activo.
    public async Task<EdificioOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        CancellationToken cancellationToken = default)
    {
        var existing = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Edificio no encontrado.");

        await edificioCommandRepository.SetActivoAsync(id, activo, cancellationToken);

        return new EdificioOperationResultDto
        {
            IsSuccess = true,
            Message = activo ? "Edificio activado correctamente." : "Edificio desactivado correctamente.",
            EdificioId = id
        };
    }

    public async Task<EdificioOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Edificio no encontrado.");

        if (await edificioQueryRepository.TienePisosEnEdificioAsync(id, cancellationToken))
            return Fail("No se puede eliminar el edificio: tiene pisos registrados. Elimine los pisos primero.");

        try
        {
            await edificioCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (EdificioConReferenciasException)
        {
            return Fail("No se puede eliminar: el edificio tiene referencias asociadas. Elimine o reasigne esos registros primero.");
        }

        return new EdificioOperationResultDto
        {
            IsSuccess = true,
            Message = "Edificio eliminado permanentemente de la base de datos.",
            EdificioId = id
        };
    }

    // La sede debe existir y estar activa para asignar o mover un edificio.
    private async Task<string?> ValidarSedeActivaAsync(Guid sedeId, CancellationToken cancellationToken)
    {
        var sede = await sedeQueryRepository.GetByIdAsync(sedeId, cancellationToken);
        if (sede is null)
            return "La sede seleccionada no existe.";

        if (!sede.Activo)
            return "La sede seleccionada no está activa.";

        return null;
    }

    // DTO listado.
    private static EdificioListItemDto ToListItemDto(Edificio e, bool tienePisos) => new()
    {
        Id = e.Id,
        SedeId = e.SedeId,
        Codigo = e.Codigo,
        Nombre = e.Nombre,
        Activo = e.Activo,
        TienePisos = tienePisos
    };

    // DTO detalle.
    private static EdificioDetailDto ToDetailDto(Edificio e) => new()
    {
        Id = e.Id,
        SedeId = e.SedeId,
        Codigo = e.Codigo,
        Nombre = e.Nombre,
        Activo = e.Activo
    };

    // Operación fallida con mensaje.
    private static EdificioOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
