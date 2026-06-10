using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Usuarios;

public static class UsuarioRolesFormHelper
{
    public static bool TryBuildRolesFromPerfil(
        string perfilCodigo,
        out List<string> roles,
        out string? error)
    {
        roles = [];

        if (string.IsNullOrWhiteSpace(perfilCodigo))
        {
            error = "Selecciona un perfil de acceso.";
            return false;
        }

        if (perfilCodigo.Equals(Core.Roles.SuperAdmin, StringComparison.OrdinalIgnoreCase))
            roles.Add(Core.Roles.SuperAdmin);
        else if (perfilCodigo.Equals(Core.Roles.Admin, StringComparison.OrdinalIgnoreCase))
            roles.Add(Core.Roles.Admin);
        else if (perfilCodigo.Equals(Core.Roles.Solicitante, StringComparison.OrdinalIgnoreCase))
            roles.Add(Core.Roles.Solicitante);
        else
        {
            error = "Perfil de acceso no válido.";
            return false;
        }

        error = null;
        return true;
    }

    public static string ResolverPerfilDesdeRoles(IReadOnlyList<string> roles)
    {
        if (roles.Any(r => r.Equals(Core.Roles.SuperAdmin, StringComparison.OrdinalIgnoreCase)))
            return Core.Roles.SuperAdmin;

        if (roles.Any(r => r.Equals(Core.Roles.Admin, StringComparison.OrdinalIgnoreCase)))
            return Core.Roles.Admin;

        if (roles.Any(r => r.Equals(Core.Roles.Solicitante, StringComparison.OrdinalIgnoreCase)))
            return Core.Roles.Solicitante;

        return Core.Roles.Solicitante;
    }

    public static bool RequiereDependencia(string perfilCodigo) =>
        perfilCodigo.Equals(Core.Roles.Admin, StringComparison.OrdinalIgnoreCase);
}
