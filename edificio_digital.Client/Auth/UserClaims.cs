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
}
