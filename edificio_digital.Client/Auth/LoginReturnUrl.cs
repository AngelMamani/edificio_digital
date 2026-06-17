using System.Security.Claims;
using AppConstants = edificio_digital.Client.Common.ClientAppConstants;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Auth;

// Presentation: login con retorno seguro a la ruta solicitada.
public static class LoginReturnUrl
{
    public const string QueryParam = "returnUrl";

    public static string ToLogin(string? returnPath = null)
    {
        if (string.IsNullOrWhiteSpace(returnPath) || !IsSafeLocalPath(returnPath))
            return AppConstants.BlazorRoutes.Login;

        return $"{AppConstants.BlazorRoutes.Login}?{QueryParam}={Uri.EscapeDataString(Normalize(returnPath))}";
    }

    public static string ToLogin(Microsoft.AspNetCore.Components.NavigationManager nav)
    {
        var relative = nav.ToBaseRelativePath(nav.Uri);
        if (string.IsNullOrWhiteSpace(relative))
            return AppConstants.BlazorRoutes.Login;

        return ToLogin("/" + relative.TrimStart('/'));
    }

    public static bool TryParse(Microsoft.AspNetCore.Components.NavigationManager nav, out string path)
    {
        path = string.Empty;
        var uri = nav.ToAbsoluteUri(nav.Uri);
        if (!TryGetQueryValue(uri.Query, QueryParam, out var raw))
            return false;

        if (string.IsNullOrWhiteSpace(raw))
            return false;

        path = Normalize(Uri.UnescapeDataString(raw));
        return IsSafeLocalPath(path);
    }

    private static bool TryGetQueryValue(string query, string key, out string value)
    {
        value = string.Empty;
        if (string.IsNullOrEmpty(query))
            return false;

        foreach (var part in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            if (pair.Length != 2)
                continue;

            if (!string.Equals(Uri.UnescapeDataString(pair[0]), key, StringComparison.OrdinalIgnoreCase))
                continue;

            value = pair[1];
            return true;
        }

        return false;
    }

    public static bool IsSafeLocalPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        path = Normalize(path);
        if (path.StartsWith("//", StringComparison.Ordinal) || path.Contains("://", StringComparison.Ordinal))
            return false;

        return !path.StartsWith(AppConstants.BlazorRoutes.Login, StringComparison.OrdinalIgnoreCase)
            && !path.StartsWith(AppConstants.BlazorRoutes.AccessDenied, StringComparison.OrdinalIgnoreCase);
    }

    public static bool CanAccess(ClaimsPrincipal user, string path)
    {
        path = Normalize(path);

        if (path.StartsWith(AppConstants.BlazorRoutes.AdminHome, StringComparison.OrdinalIgnoreCase))
            return user.IsInRole(Core.Roles.SuperAdmin) || user.IsInRole(Core.Roles.Admin);

        if (IsRutaReserva(path))
            return user.IsInRole(Core.Roles.Solicitante);

        return true;
    }

    private static bool IsRutaReserva(string path) =>
        path.Equals(AppConstants.BlazorRoutes.Reservas.MiCuenta, StringComparison.OrdinalIgnoreCase)
        || path.Equals(AppConstants.BlazorRoutes.Reservas.Reservar, StringComparison.OrdinalIgnoreCase)
        || path.Equals(AppConstants.BlazorRoutes.Reservas.MisReservas, StringComparison.OrdinalIgnoreCase)
        || path.Equals(AppConstants.BlazorRoutes.Reservas.Disponibilidad, StringComparison.OrdinalIgnoreCase)
        || path.Equals(AppConstants.BlazorRoutes.Reservas.Ambientes, StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/solicitante/", StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "/";

        return path.StartsWith('/') ? path : "/" + path;
    }
}
