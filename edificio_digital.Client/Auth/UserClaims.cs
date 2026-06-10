using System.Security.Claims;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Auth;

public static class UserClaims
{
    public static string? GetDisplayName(ClaimsPrincipal user) =>
        user.FindFirst(Core.Claims.NombreCompleto)?.Value
        ?? user.FindFirst(ClaimTypes.Name)?.Value
        ?? user.Identity?.Name;

    public static string? GetDisplayEmail(ClaimsPrincipal user) =>
        user.FindFirst(Core.Claims.Email)?.Value
        ?? user.FindFirst(ClaimTypes.Email)?.Value;

    public static bool IsSuperAdmin(ClaimsPrincipal user) =>
        user.IsInRole(Core.Roles.SuperAdmin);

    public static bool IsAdminDependencia(ClaimsPrincipal user) =>
        user.IsInRole(Core.Roles.Admin) && !user.IsInRole(Core.Roles.SuperAdmin);

    public static Guid? GetDependenciaId(ClaimsPrincipal user)
    {
        var raw = user.FindFirst(Core.Claims.DependenciaId)?.Value;
        return Guid.TryParse(raw, out var id) && id != Guid.Empty ? id : null;
    }
}
