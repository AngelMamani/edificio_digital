using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Usuarios;

public static class UsuarioRoleLabels
{
    public static string FormatearRoles(IReadOnlyList<string> roles)
    {
        if (roles.Count == 0)
            return "—";

        return string.Join(", ", roles.Select(FormatearRol));
    }

    public static string FormatearRol(string codigo) =>
        codigo.Equals(Core.Roles.SuperAdmin, StringComparison.OrdinalIgnoreCase)
            ? Core.Roles.Display.SuperAdmin
            : codigo.Equals(Core.Roles.Admin, StringComparison.OrdinalIgnoreCase)
                ? Core.Roles.Display.Admin
                : codigo.Equals(Core.Roles.Solicitante, StringComparison.OrdinalIgnoreCase)
                    ? Core.Roles.Display.Solicitante
                    : codigo;
}
