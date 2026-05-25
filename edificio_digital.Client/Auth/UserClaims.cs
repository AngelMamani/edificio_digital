using System.Security.Claims;
using edificio_digital.Models.Common;

namespace edificio_digital.Client.Auth;

public static class UserClaims
{
    public static string? GetDisplayName(ClaimsPrincipal user) =>
        user.FindFirst(AppConstants.Claims.NombreCompleto)?.Value
        ?? user.FindFirst(ClaimTypes.Name)?.Value
        ?? user.Identity?.Name;

    public static string? GetDisplayEmail(ClaimsPrincipal user) =>
        user.FindFirst(AppConstants.Claims.Email)?.Value
        ?? user.FindFirst(ClaimTypes.Email)?.Value;
}
