using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Sedes;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Estructura.Sedes;
using edificio_digital.Service.Auditoria;

namespace edificio_digital.Service.Estructura.Sedes;

// Casos de uso de Sedes: validaciones de aplicación y delegación a puertos del dominio.
public class SedeService(
    ISedeRepository sedeRepository,
    ISedeQueryRepository sedeQueryRepository,
    ISedeCommandRepository sedeCommandRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : ISedeService
{
    // Lista sedes y mapea a DTO de fila.
    public async Task<IReadOnlyList<SedeListItemDto>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var sedes = await sedeRepository.ListAsync(soloActivas, cancellationToken);
        var sedeIdsConEdificios = await edificioQueryRepository.GetSedeIdsConEdificiosAsync(cancellationToken);
        return sedes.Select(s => ToListItemDto(s, sedeIdsConEdificios.Contains(s.Id))).ToList();
    }

    // Detalle por id.
    public async Task<SedeDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sede = await sedeQueryRepository.GetByIdAsync(id, cancellationToken);
        if (sede is null)
            return null;

        return new SedeDetailDto
        {
            Id = sede.Id,
            Codigo = sede.Codigo,
            Nombre = sede.Nombre,
            Direccion = sede.Direccion,
            Activo = sede.Activo,
            Trazabilidad = await AuditoriaTrazabilidadMapper.ToDtoAsync(sede, usuarioQueryRepository, cancellationToken)
        };
    }

    // Alta de sede con validación de código único.
    public async Task<SedeOperationResultDto> CreateAsync(
        CrearSedeRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var sede = new Sede
        {
            Id = Guid.NewGuid(),
            Codigo = Sede.NormalizarCodigo(request.Codigo),
            Nombre = Sede.NormalizarNombre(request.Nombre),
            Direccion = string.IsNullOrWhiteSpace(request.Direccion) ? null : request.Direccion.Trim(),
            Activo = request.Activo
        };
        RegistroAuditableAplicar.MarcarCreacion(sede, auditoria);

        var validationError = sede.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await sedeQueryRepository.ExistsByCodigoAsync(sede.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe una sede con ese código.");

        await sedeCommandRepository.AddAsync(sede, cancellationToken);

        return new SedeOperationResultDto
        {
            IsSuccess = true,
            Message = "Sede creada correctamente.",
            SedeId = sede.Id
        };
    }

    // Actualización de sede existente.
    public async Task<SedeOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarSedeRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await sedeQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Sede no encontrada.");

        var sede = new Sede
        {
            Id = id,
            Codigo = Sede.NormalizarCodigo(request.Codigo),
            Nombre = Sede.NormalizarNombre(request.Nombre),
            Direccion = string.IsNullOrWhiteSpace(request.Direccion) ? null : request.Direccion.Trim(),
            Activo = request.Activo
        };
        RegistroAuditableAplicar.PreservarCreacion(sede, existing);
        RegistroAuditableAplicar.MarcarModificacion(sede, auditoria);

        var validationError = sede.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await sedeQueryRepository.ExistsByCodigoAsync(sede.Codigo, id, cancellationToken))
            return Fail("Ya existe otra sede con ese código.");

        await sedeCommandRepository.UpdateAsync(sede, cancellationToken);

        return new SedeOperationResultDto
        {
            IsSuccess = true,
            Message = "Sede actualizada correctamente.",
            SedeId = id
        };
    }

    // Cambia solo el flag activo.
    public async Task<SedeOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await sedeQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Sede no encontrada.");

        var sede = new Sede
        {
            Id = id,
            Codigo = existing.Codigo,
            Nombre = existing.Nombre,
            Direccion = existing.Direccion,
            Activo = activo
        };
        RegistroAuditableAplicar.PreservarCreacion(sede, existing);
        RegistroAuditableAplicar.MarcarModificacion(sede, auditoria);

        await sedeCommandRepository.UpdateAsync(sede, cancellationToken);

        return new SedeOperationResultDto
        {
            IsSuccess = true,
            Message = activo ? "Sede activada correctamente." : "Sede desactivada correctamente.",
            SedeId = id
        };
    }

    public async Task<SedeOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await sedeQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Sede no encontrada.");

        if (await edificioQueryRepository.TieneEdificiosEnSedeAsync(id, cancellationToken))
            return Fail("No se puede eliminar la sede: tiene edificios registrados. Elimine los edificios de esta sede primero.");

        try
        {
            await sedeCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (SedeConReferenciasException)
        {
            return Fail("No se puede eliminar: la sede tiene dependencias u otras referencias asociadas. Elimine o reasigne esos registros primero.");
        }

        return new SedeOperationResultDto
        {
            IsSuccess = true,
            Message = "Sede eliminada permanentemente de la base de datos.",
            SedeId = id
        };
    }

    // DTO listado.
    private static SedeListItemDto ToListItemDto(Sede s, bool tieneEdificios) => new()
    {
        Id = s.Id,
        Codigo = s.Codigo,
        Nombre = s.Nombre,
        Direccion = s.Direccion,
        Activo = s.Activo,
        TieneEdificios = tieneEdificios
    };

    // Operación fallida con mensaje.
    private static SedeOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
