using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Usuarios;

namespace edificio_digital.Client.Services.Usuarios;

public static class UsuarioListItemMapper
{
    public static UsuarioListItemDto Copiar(UsuarioListItemDto u) => new()
    {
        Id = u.Id,
        NombreUsuario = u.NombreUsuario,
        Email = u.Email,
        NombreCompleto = u.NombreCompleto,
        Tipo = u.Tipo,
        Activo = u.Activo,
        DependenciaId = u.DependenciaId,
        Roles = [.. u.Roles]
    };

    public static UsuarioListItemDto FromCreateRequest(CrearUsuarioRequestDto payload)
    {
        var roles = payload.Roles.ToList();
        var email = payload.Email.Trim();
        return new()
        {
            Id = Guid.NewGuid(),
            NombreUsuario = Usuario.DerivarNombreUsuarioDesdeEmail(email),
            Email = email,
            NombreCompleto = payload.NombreCompleto.Trim(),
            Tipo = UsuarioTipos.DesdeRoles(roles),
            Activo = true,
            DependenciaId = payload.DependenciaId,
            Roles = roles
        };
    }

    public static UsuarioListItemDto FromUpdate(Guid id, ActualizarUsuarioRequestDto payload)
    {
        var roles = payload.Roles.ToList();
        var email = payload.Email.Trim();
        return new()
        {
            Id = id,
            NombreUsuario = Usuario.DerivarNombreUsuarioDesdeEmail(email),
            Email = email,
            NombreCompleto = payload.NombreCompleto.Trim(),
            Tipo = UsuarioTipos.DesdeRoles(roles),
            Activo = payload.Activo,
            DependenciaId = payload.DependenciaId,
            Roles = roles
        };
    }

    public static UsuarioListItemDto FromDetail(Guid id, UsuarioDetailDto detalle) => new()
    {
        Id = id,
        NombreUsuario = detalle.NombreUsuario,
        Email = detalle.Email,
        NombreCompleto = detalle.NombreCompleto,
        Tipo = detalle.Tipo,
        Activo = detalle.Activo,
        DependenciaId = detalle.DependenciaId,
        Roles = [.. detalle.Roles]
    };

    public static ActualizarUsuarioRequestDto ToUpdateRequest(UsuarioListItemDto u, bool? activoOverride = null) => new()
    {
        Email = u.Email,
        NombreCompleto = u.NombreCompleto,
        Activo = activoOverride ?? u.Activo,
        DependenciaId = u.DependenciaId,
        Roles = [.. u.Roles]
    };

    public static string ClaveAlta(UsuarioListItemDto u) =>
        u.Email.Trim().ToLowerInvariant();
}
