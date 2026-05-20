using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Domain.Seguridad.UsuariosRoles;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Seguridad.UsuariosRoles;

namespace edificio_digital.Service.Seguridad.UsuariosRoles;

// Casos de uso de asignación de roles a usuarios con vigencia temporal.
public class UsuarioRolService(
    IUsuarioRolRepository usuarioRolRepository,
    IUsuarioRolQueryRepository usuarioRolQueryRepository,
    IUsuarioRolCommandRepository usuarioRolCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IRolQueryRepository rolQueryRepository) : IUsuarioRolService
{
    public async Task<IReadOnlyList<UsuarioRolListItemDto>> ListAsync(
        Guid? usuarioId = null,
        Guid? rolId = null,
        bool soloVigentes = false,
        CancellationToken cancellationToken = default)
    {
        var items = await usuarioRolRepository.ListAsync(usuarioId, rolId, soloVigentes, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<UsuarioRolDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await usuarioRolQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<UsuarioRolOperationResultDto> CreateAsync(
        CrearUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await usuarioQueryRepository.GetByIdAsync(request.UsuarioId, cancellationToken) is null)
            return Fail("El usuario no existe.");

        if (await rolQueryRepository.GetByIdAsync(request.RolId, cancellationToken) is null)
            return Fail("El rol no existe.");

        var asignacion = new UsuarioRol
        {
            Id = Guid.NewGuid(),
            UsuarioId = request.UsuarioId,
            RolId = request.RolId,
            VigenciaDesde = request.VigenciaDesde,
            VigenciaHasta = request.VigenciaHasta
        };

        var validationError = asignacion.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioRolQueryRepository.ExistsVigenciaDuplicadaAsync(
                asignacion.UsuarioId,
                asignacion.RolId,
                asignacion.VigenciaDesde,
                cancellationToken: cancellationToken))
            return Fail("Ya existe una asignación con la misma vigencia desde para ese usuario y rol.");

        await usuarioRolCommandRepository.AddAsync(asignacion, cancellationToken);

        return new UsuarioRolOperationResultDto
        {
            IsSuccess = true,
            Message = "Rol asignado al usuario correctamente.",
            UsuarioRolId = asignacion.Id
        };
    }

    public async Task<UsuarioRolOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await usuarioRolQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Asignación usuario-rol no encontrada.");

        var asignacion = new UsuarioRol
        {
            Id = id,
            UsuarioId = existing.UsuarioId,
            RolId = existing.RolId,
            VigenciaDesde = request.VigenciaDesde,
            VigenciaHasta = request.VigenciaHasta
        };

        var validationError = asignacion.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioRolQueryRepository.ExistsVigenciaDuplicadaAsync(
                asignacion.UsuarioId,
                asignacion.RolId,
                asignacion.VigenciaDesde,
                id,
                cancellationToken))
            return Fail("Ya existe otra asignación con la misma vigencia desde para ese usuario y rol.");

        await usuarioRolCommandRepository.UpdateAsync(asignacion, cancellationToken);

        return new UsuarioRolOperationResultDto
        {
            IsSuccess = true,
            Message = "Asignación actualizada correctamente.",
            UsuarioRolId = id
        };
    }

    public async Task<UsuarioRolOperationResultDto> FinalizarVigenciaAsync(
        Guid id,
        FinalizarUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await usuarioRolQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Asignación usuario-rol no encontrada.");

        if (existing.VigenciaHasta is not null)
            return Fail("La asignación ya tiene vigencia cerrada.");

        if (request.VigenciaHasta < existing.VigenciaDesde)
            return Fail("La vigencia hasta no puede ser anterior a la vigencia desde.");

        await usuarioRolCommandRepository.FinalizarVigenciaAsync(
            id,
            request.VigenciaHasta,
            cancellationToken);

        return new UsuarioRolOperationResultDto
        {
            IsSuccess = true,
            Message = "Vigencia finalizada correctamente.",
            UsuarioRolId = id
        };
    }

    private static UsuarioRolListItemDto ToListItemDto(UsuarioRol ur) => new()
    {
        Id = ur.Id,
        UsuarioId = ur.UsuarioId,
        RolId = ur.RolId,
        VigenciaDesde = ur.VigenciaDesde,
        VigenciaHasta = ur.VigenciaHasta
    };

    private static UsuarioRolDetailDto ToDetailDto(UsuarioRol ur) => new()
    {
        Id = ur.Id,
        UsuarioId = ur.UsuarioId,
        RolId = ur.RolId,
        VigenciaDesde = ur.VigenciaDesde,
        VigenciaHasta = ur.VigenciaHasta
    };

    private static UsuarioRolOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
