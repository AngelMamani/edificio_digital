using edificio_digital.Models.Domain.Auth;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Usuarios;

namespace edificio_digital.Service.Usuarios;

// Casos de uso del módulo Usuarios: orquesta puertos y delega reglas a la entidad Usuario.
public class UsuarioService(
    IUsuarioRepository usuarioRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IUsuarioCommandRepository usuarioCommandRepository,
    IPasswordHasher passwordHasher) : IUsuarioService
{
    public async Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var usuarios = await usuarioRepository.ListAsync(cancellationToken);
        return usuarios.Select(ToListItemDto).ToList();
    }

    public async Task<UsuarioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var usuario = await usuarioQueryRepository.GetByIdAsync(id, cancellationToken);
        return usuario is null ? null : ToDetailDto(usuario);
    }

    public async Task<UsuarioOperationResultDto> CreateAsync(
        CrearUsuarioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var usuario = CrearEntidadDesdeRequest(Guid.NewGuid(), request, activo: true);

        var validationError = usuario.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioQueryRepository.ExistsByEmailAsync(usuario.Email, cancellationToken: cancellationToken))
            return Fail("Ya existe un usuario con ese correo electrónico.");

        if (await usuarioQueryRepository.ExistsByNombreUsuarioAsync(usuario.NombreUsuario, cancellationToken: cancellationToken))
            return Fail("Ya existe un usuario con ese nombre de usuario.");

        if (UsuarioSistemaSeed.EsCuentaReservadaParaAlta(usuario.Email, usuario.NombreUsuario))
            return Fail(
                "El correo admin@edificiodigital.com y el usuario «admin» son de la cuenta del sistema. " +
                "Crea administradores adicionales con otro correo y otro nombre de usuario.");

        var hash = passwordHasher.Hash(request.Contrasena);
        await usuarioCommandRepository.AddAsync(usuario, hash, cancellationToken);
        await usuarioCommandRepository.ReplaceRolesAsync(usuario.Id, usuario.Roles, cancellationToken);

        return new UsuarioOperationResultDto
        {
            IsSuccess = true,
            Message = "Usuario creado correctamente.",
            UsuarioId = usuario.Id
        };
    }

    public async Task<UsuarioOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existente = await usuarioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return Fail("Usuario no encontrado.");

        var usuario = CrearEntidadDesdeRequest(id, request, request.Activo);

        var validationError = usuario.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioQueryRepository.ExistsByEmailAsync(usuario.Email, id, cancellationToken))
            return Fail("Ya existe otro usuario con ese correo electrónico.");

        if (await usuarioQueryRepository.ExistsByNombreUsuarioAsync(usuario.NombreUsuario, id, cancellationToken))
            return Fail("Ya existe otro usuario con ese nombre de usuario.");

        var errorUltimoAdmin = await ValidarNoEliminarUltimoAdminActivoAsync(existente, usuario, cancellationToken);
        if (errorUltimoAdmin is not null)
            return Fail(errorUltimoAdmin);

        await usuarioCommandRepository.UpdateAsync(usuario, cancellationToken);
        await usuarioCommandRepository.ReplaceRolesAsync(id, usuario.Roles, cancellationToken);

        return new UsuarioOperationResultDto
        {
            IsSuccess = true,
            Message = "Usuario actualizado correctamente.",
            UsuarioId = id
        };
    }

    private static Usuario CrearEntidadDesdeRequest(
        Guid id,
        CrearUsuarioRequestDto request,
        bool activo) => new()
    {
        Id = id,
        NombreUsuario = Usuario.NormalizarNombreUsuario(request.NombreUsuario),
        Email = Usuario.NormalizarEmail(request.Email),
        NombreCompleto = Usuario.NormalizarNombreCompleto(request.NombreCompleto),
        Tipo = Usuario.NormalizarTipo(request.Tipo),
        Activo = activo,
        DependenciaId = request.DependenciaId,
        Roles = UsuarioRolesProyeccion.NormalizarCodigos(request.Roles)
    };

    private static Usuario CrearEntidadDesdeRequest(
        Guid id,
        ActualizarUsuarioRequestDto request,
        bool activo) => new()
    {
        Id = id,
        NombreUsuario = Usuario.NormalizarNombreUsuario(request.NombreUsuario),
        Email = Usuario.NormalizarEmail(request.Email),
        NombreCompleto = Usuario.NormalizarNombreCompleto(request.NombreCompleto),
        Tipo = Usuario.NormalizarTipo(request.Tipo),
        Activo = activo,
        DependenciaId = request.DependenciaId,
        Roles = UsuarioRolesProyeccion.NormalizarCodigos(request.Roles)
    };

    private static UsuarioListItemDto ToListItemDto(Usuario u) => new()
    {
        Id = u.Id,
        NombreUsuario = u.NombreUsuario,
        Email = u.Email,
        NombreCompleto = u.NombreCompleto,
        Tipo = u.Tipo,
        Activo = u.Activo,
        DependenciaId = u.DependenciaId,
        Roles = u.Roles
    };

    private static UsuarioDetailDto ToDetailDto(Usuario u) => new()
    {
        Id = u.Id,
        NombreUsuario = u.NombreUsuario,
        Email = u.Email,
        NombreCompleto = u.NombreCompleto,
        Tipo = u.Tipo,
        Activo = u.Activo,
        DependenciaId = u.DependenciaId,
        Roles = u.Roles
    };

    private async Task<string?> ValidarNoEliminarUltimoAdminActivoAsync(
        Usuario antes,
        Usuario despues,
        CancellationToken cancellationToken)
    {
        var eraAdminActivo = antes.Activo
            && antes.Roles.Any(r => r.Equals(UsuarioRolesProyeccion.Admin, StringComparison.OrdinalIgnoreCase));
        var seraAdminActivo = despues.Activo
            && despues.Roles.Any(r => r.Equals(UsuarioRolesProyeccion.Admin, StringComparison.OrdinalIgnoreCase));

        if (!eraAdminActivo || seraAdminActivo)
            return null;

        var otrosAdmins = await usuarioQueryRepository.CountActiveUsersWithRoleAsync(
            UsuarioRolesProyeccion.Admin,
            antes.Id,
            cancellationToken);

        if (otrosAdmins == 0)
            return "No se puede quitar el rol administrador ni desactivar al último administrador activo del sistema.";

        return null;
    }

    private static UsuarioOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
