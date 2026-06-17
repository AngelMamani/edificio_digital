using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Domain.Estructura.Sedes;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Service.Auditoria;
using edificio_digital.Service.Estructura.Pisos;

namespace edificio_digital.Service.Estructura.Edificios;

// Casos de uso de Edificios: valida sede activa, unicidad de código por sede y delega a puertos.
public class EdificioService(
    IEdificioRepository edificioRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IEdificioCommandRepository edificioCommandRepository,
    ISedeQueryRepository sedeQueryRepository,
    IPisoService pisoService,
    IPisoCommandRepository pisoCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IEdificioService
{
    // Lista edificios y mapea a DTO de fila.
    public async Task<IReadOnlyList<EdificioListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var edificios = await edificioRepository.ListAsync(sedeId, soloActivos, cancellationToken);
        var edificioIdsConPisos = await edificioQueryRepository.GetEdificioIdsConPisosAsync(cancellationToken);
        var edificioIdsConAmbientes = await edificioQueryRepository.GetEdificioIdsConAmbientesAsync(cancellationToken);
        return edificios.Select(e => ToListItemDto(
            e,
            edificioIdsConPisos.Contains(e.Id),
            edificioIdsConAmbientes.Contains(e.Id))).ToList();
    }

    // Detalle por id.
    public async Task<EdificioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var edificio = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (edificio is null)
            return null;

        return new EdificioDetailDto
        {
            Id = edificio.Id,
            SedeId = edificio.SedeId,
            Codigo = edificio.Codigo,
            Nombre = edificio.Nombre,
            TotalPisos = edificio.TotalPisos,
            Activo = edificio.Activo,
            Trazabilidad = await AuditoriaTrazabilidadMapper.ToDtoAsync(edificio, usuarioQueryRepository, cancellationToken)
        };
    }

    // Alta de edificio con validación de sede y código único en la sede.
    public async Task<EdificioOperationResultDto> CreateAsync(
        CrearEdificioRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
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
            TotalPisos = request.TotalPisos,
            Activo = request.Activo
        };
        RegistroAuditableAplicar.MarcarCreacion(edificio, auditoria);

        var validationError = edificio.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await edificioQueryRepository.ExistsByCodigoEnSedeAsync(
                edificio.SedeId, edificio.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un edificio con ese código en la sede seleccionada.");

        await edificioCommandRepository.AddAsync(edificio, cancellationToken);

        var syncPisos = await pisoService.EnsurePisosForEdificioAsync(edificio.Id, edificio.TotalPisos, cancellationToken);
        if (!syncPisos.IsSuccess)
            return Fail(syncPisos.Message);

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
        AuditoriaRegistroContexto? auditoria = null,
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
            TotalPisos = request.TotalPisos,
            Activo = request.Activo
        };
        RegistroAuditableAplicar.PreservarCreacion(edificio, existing);
        RegistroAuditableAplicar.MarcarModificacion(edificio, auditoria);

        var validationError = edificio.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await edificioQueryRepository.ExistsByCodigoEnSedeAsync(
                edificio.SedeId, edificio.Codigo, id, cancellationToken))
            return Fail("Ya existe otro edificio con ese código en la sede seleccionada.");

        await edificioCommandRepository.UpdateAsync(edificio, cancellationToken);

        var syncPisos = await pisoService.EnsurePisosForEdificioAsync(edificio.Id, edificio.TotalPisos, cancellationToken);
        if (!syncPisos.IsSuccess)
            return Fail(syncPisos.Message);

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
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await edificioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Edificio no encontrado.");

        var edificio = new Edificio
        {
            Id = id,
            SedeId = existing.SedeId,
            Codigo = existing.Codigo,
            Nombre = existing.Nombre,
            TotalPisos = existing.TotalPisos,
            Activo = activo
        };
        RegistroAuditableAplicar.PreservarCreacion(edificio, existing);
        RegistroAuditableAplicar.MarcarModificacion(edificio, auditoria);

        await edificioCommandRepository.UpdateAsync(edificio, cancellationToken);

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

        if (await edificioQueryRepository.TieneAmbientesEnEdificioAsync(id, cancellationToken))
            return Fail("No se puede eliminar el edificio: tiene ambientes en sus pisos. Elimine los ambientes primero.");

        try
        {
            if (await edificioQueryRepository.TienePisosEnEdificioAsync(id, cancellationToken))
                await pisoCommandRepository.DeleteAllByEdificioAsync(id, cancellationToken);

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
    private static EdificioListItemDto ToListItemDto(Edificio e, bool tienePisos, bool tieneAmbientes) => new()
    {
        Id = e.Id,
        SedeId = e.SedeId,
        Codigo = e.Codigo,
        Nombre = e.Nombre,
        TotalPisos = e.TotalPisos,
        Activo = e.Activo,
        TienePisos = tienePisos,
        TieneAmbientes = tieneAmbientes
    };

    // Operación fallida con mensaje.
    private static EdificioOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
