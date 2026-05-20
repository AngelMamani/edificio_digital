using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Seguridad.Roles;

namespace edificio_digital.Service.Seguridad.Roles;

// Casos de uso del catálogo de roles: unicidad de código y validación de dominio.
public class RolService(
    IRolRepository rolRepository,
    IRolQueryRepository rolQueryRepository,
    IRolCommandRepository rolCommandRepository) : IRolService
{
    public async Task<IReadOnlyList<RolListItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var roles = await rolRepository.ListAsync(cancellationToken);
        return roles.Select(ToListItemDto).ToList();
    }

    public async Task<RolDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var rol = await rolQueryRepository.GetByIdAsync(id, cancellationToken);
        return rol is null ? null : ToDetailDto(rol);
    }

    public async Task<RolOperationResultDto> CreateAsync(
        CrearRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var rol = new Rol
        {
            Id = Guid.NewGuid(),
            Codigo = Rol.NormalizarCodigo(request.Codigo),
            Nombre = Rol.NormalizarNombre(request.Nombre)
        };

        var validationError = rol.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await rolQueryRepository.ExistsByCodigoAsync(rol.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un rol con ese código.");

        await rolCommandRepository.AddAsync(rol, cancellationToken);

        return new RolOperationResultDto
        {
            IsSuccess = true,
            Message = "Rol creado correctamente.",
            RolId = rol.Id
        };
    }

    public async Task<RolOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await rolQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Rol no encontrado.");

        var rol = new Rol
        {
            Id = id,
            Codigo = Rol.NormalizarCodigo(request.Codigo),
            Nombre = Rol.NormalizarNombre(request.Nombre)
        };

        var validationError = rol.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await rolQueryRepository.ExistsByCodigoAsync(rol.Codigo, id, cancellationToken))
            return Fail("Ya existe otro rol con ese código.");

        await rolCommandRepository.UpdateAsync(rol, cancellationToken);

        return new RolOperationResultDto
        {
            IsSuccess = true,
            Message = "Rol actualizado correctamente.",
            RolId = id
        };
    }

    private static RolListItemDto ToListItemDto(Rol r) => new()
    {
        Id = r.Id,
        Codigo = r.Codigo,
        Nombre = r.Nombre
    };

    private static RolDetailDto ToDetailDto(Rol r) => new()
    {
        Id = r.Id,
        Codigo = r.Codigo,
        Nombre = r.Nombre
    };

    private static RolOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
