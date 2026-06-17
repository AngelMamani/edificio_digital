using System.Security.Claims;
using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Common;

namespace edificio_digital.Security;

public static class HttpAuditoriaExtensions
{
    public static AuditoriaRegistroContexto CrearContextoAuditoria(this HttpContext http, ClaimsPrincipal user)
    {
        Guid? actorId = null;
        var raw = user.FindFirst(AppConstants.Claims.UserId)?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(raw, out var id) && id != Guid.Empty)
            actorId = id;

        return new AuditoriaRegistroContexto
        {
            ActorUsuarioId = actorId,
            DireccionIp = ObtenerDireccionIp(http),
            AgenteUsuario = Truncar(http.Request.Headers.UserAgent.ToString(), 250)
        };
    }

    private static string? ObtenerDireccionIp(HttpContext http)
    {
        var forwarded = http.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
            return Truncar(forwarded.Split(',')[0].Trim(), 50);

        return Truncar(http.Connection.RemoteIpAddress?.ToString(), 50);
    }

    private static string? Truncar(string? value, int max) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Length <= max ? value : value[..max];
}
