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

        var validationError = ValidarUsuario(usuario);
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioQueryRepository.ExistsByEmailAsync(usuario.Email, cancellationToken: cancellationToken))
            return Fail("Ya existe un usuario con ese correo electrónico.");

        if (await usuarioQueryRepository.ExistsByNombreUsuarioAsync(usuario.NombreUsuario, cancellationToken: cancellationToken))
            return Fail("Ya existe un usuario con ese identificador derivado del correo.");

        if (UsuarioSistemaSeed.EsCuentaReservadaParaAlta(usuario.Email, usuario.NombreUsuario))
            return Fail($"El correo {UsuarioSistemaSeed.Email} está reservado para el super administrador del sistema.");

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

        var validationError = ValidarUsuario(usuario);
        if (validationError is not null)
            return Fail(validationError);

        if (await usuarioQueryRepository.ExistsByEmailAsync(usuario.Email, id, cancellationToken))
            return Fail("Ya existe otro usuario con ese correo electrónico.");

        if (await usuarioQueryRepository.ExistsByNombreUsuarioAsync(usuario.NombreUsuario, id, cancellationToken))
            return Fail("Ya existe otro usuario con ese identificador derivado del correo.");

        var errorUltimoPrivilegiado = await ValidarNoQuitarUltimoSuperAdminActivoAsync(existente, usuario, cancellationToken);
        if (errorUltimoPrivilegiado is not null)
            return Fail(errorUltimoPrivilegiado);

        await usuarioCommandRepository.UpdateAsync(usuario, cancellationToken);
        await usuarioCommandRepository.ReplaceRolesAsync(id, usuario.Roles, cancellationToken);

        return new UsuarioOperationResultDto
        {
            IsSuccess = true,
            Message = "Usuario actualizado correctamente.",
            UsuarioId = id
        };
    }

    public async Task<UsuarioOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existente = await usuarioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return Fail("Usuario no encontrado.");

        if (UsuarioSistemaSeed.EsEmailReservado(existente.Email)
            || UsuarioSistemaSeed.EsNombreUsuarioReservado(existente.NombreUsuario))
            return Fail("No se puede eliminar la cuenta del super administrador del sistema.");

        if (EsSuperAdminActivo(existente))
        {
            var otros = await usuarioQueryRepository.CountActiveUsersWithRoleAsync(
                UsuarioRolesProyeccion.SuperAdmin,
                existente.Id,
                cancellationToken);
            if (otros == 0)
                return Fail("No se puede eliminar al último super administrador activo del sistema.");
        }

        try
        {
            await usuarioCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (UsuarioConReferenciasException ex)
        {
            return Fail(ex.Message);
        }

        return new UsuarioOperationResultDto
        {
            IsSuccess = true,
            Message = "Usuario eliminado correctamente.",
            UsuarioId = id
        };
    }

    private static string? ValidarUsuario(Usuario usuario)
    {
        var errorBasico = usuario.ValidarDatosBasicos();
        if (errorBasico is not null)
            return errorBasico;

        return UsuarioRolesProyeccion.ValidarDependenciaPorPerfil(usuario.Roles, usuario.DependenciaId);
    }

    private static Usuario CrearEntidadDesdeRequest(
        Guid id,
        CrearUsuarioRequestDto request,
        bool activo)
    {
        var roles = UsuarioRolesProyeccion.NormalizarCodigos(request.Roles);
        var email = Usuario.NormalizarEmail(request.Email);
        return new()
        {
            Id = id,
            NombreUsuario = Usuario.DerivarNombreUsuarioDesdeEmail(email),
            Email = email,
            NombreCompleto = Usuario.NormalizarNombreCompleto(request.NombreCompleto),
            Tipo = UsuarioTipos.DesdeRoles(roles),
            Activo = activo,
            DependenciaId = ResolverDependenciaId(roles, request.DependenciaId),
            Roles = roles
        };
    }

    private static Usuario CrearEntidadDesdeRequest(
        Guid id,
        ActualizarUsuarioRequestDto request,
        bool activo)
    {
        var roles = UsuarioRolesProyeccion.NormalizarCodigos(request.Roles);
        var email = Usuario.NormalizarEmail(request.Email);
        return new()
        {
            Id = id,
            NombreUsuario = Usuario.DerivarNombreUsuarioDesdeEmail(email),
            Email = email,
            NombreCompleto = Usuario.NormalizarNombreCompleto(request.NombreCompleto),
            Tipo = UsuarioTipos.DesdeRoles(roles),
            Activo = activo,
            DependenciaId = ResolverDependenciaId(roles, request.DependenciaId),
            Roles = roles
        };
    }

    private static Guid? ResolverDependenciaId(IReadOnlyList<string> roles, Guid? dependenciaId)
    {
        if (roles.Count != 1)
            return null;

        return roles[0].Equals(UsuarioRolesProyeccion.Admin, StringComparison.OrdinalIgnoreCase)
            ? dependenciaId
            : null;
    }

    private static bool EsSuperAdminActivo(Usuario usuario) =>
        usuario.Activo
        && usuario.Roles.Any(r => r.Equals(UsuarioRolesProyeccion.SuperAdmin, StringComparison.OrdinalIgnoreCase));

    private async Task<string?> ValidarNoQuitarUltimoSuperAdminActivoAsync(
        Usuario antes,
        Usuario despues,
        CancellationToken cancellationToken)
    {
        var eraSuperAdminActivo = EsSuperAdminActivo(antes);
        var seraSuperAdminActivo = EsSuperAdminActivo(despues);

        if (!eraSuperAdminActivo || seraSuperAdminActivo)
            return null;

        var otros = await usuarioQueryRepository.CountActiveUsersWithRoleAsync(
            UsuarioRolesProyeccion.SuperAdmin,
            antes.Id,
            cancellationToken);

        if (otros == 0)
            return "No se puede quitar el perfil de super administrador ni desactivar al último super administrador activo.";

        return null;
    }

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

    private static UsuarioOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
