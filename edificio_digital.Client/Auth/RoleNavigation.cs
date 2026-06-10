using System.Security.Claims;
using AppConstants = edificio_digital.Client.Common.ClientAppConstants;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Auth;

/// <summary>
/// Resuelve la ruta del panel según el rol del usuario (super admin, admin o solicitante).
/// </summary>
public static class RoleNavigation
{
    public static string ResolveHomeRoute(IEnumerable<string>? roles)
    {
        var set = roles?
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim().ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase)
            ?? [];

        if (set.Contains(Core.Roles.SuperAdmin) || set.Contains(Core.Roles.Admin))
            return AppConstants.BlazorRoutes.AdminHome;
        if (set.Contains(Core.Roles.Solicitante))
            return AppConstants.BlazorRoutes.SolicitanteHome;
        return AppConstants.BlazorRoutes.Home;
    }

    public static string ResolveHomeRoute(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true)
            return AppConstants.BlazorRoutes.Login;

        if (user.IsInRole(Core.Roles.SuperAdmin) || user.IsInRole(Core.Roles.Admin))
            return AppConstants.BlazorRoutes.AdminHome;
        if (user.IsInRole(Core.Roles.Solicitante))
            return AppConstants.BlazorRoutes.SolicitanteHome;
        return AppConstants.BlazorRoutes.Home;
    }

    /// <summary>
    /// Indica si la ruta es un panel protegido por rol.
    /// </summary>
    public static bool IsPanelRoute(string? relativeUri) =>
        relativeUri?.StartsWith(AppConstants.BlazorRoutes.AdminHome, StringComparison.OrdinalIgnoreCase) == true
        || relativeUri?.StartsWith(AppConstants.BlazorRoutes.SolicitanteHome, StringComparison.OrdinalIgnoreCase) == true;
}
