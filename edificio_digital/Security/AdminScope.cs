using System.Security.Claims;
using edificio_digital.Models.Common;

namespace edificio_digital.Security;

/// <summary>
/// Alcance del panel admin: super admin (todo) vs admin de dependencia (solo su dependencia).
/// </summary>
public readonly record struct AdminScope(bool IsSuperAdmin, Guid? DependenciaId)
{
    public static AdminScope Resolve(ClaimsPrincipal user)
    {
        if (user.IsInRole(AppConstants.Roles.SuperAdmin))
            return new(true, null);

        if (user.IsInRole(AppConstants.Roles.Admin))
        {
            var raw = user.FindFirst(AppConstants.Claims.DependenciaId)?.Value;
            Guid? dependenciaId = Guid.TryParse(raw, out var id) && id != Guid.Empty ? id : null;
            return new(false, dependenciaId);
        }

        return new(false, null);
    }

    public bool PuedeAccederDependencia(Guid dependenciaId) =>
        IsSuperAdmin || (DependenciaId.HasValue && DependenciaId.Value == dependenciaId);

    public Guid? ForzarFiltroDependencia(Guid? solicitado) =>
        IsSuperAdmin ? solicitado : DependenciaId;

    public Guid? RequerirDependenciaAsignada()
    {
        if (IsSuperAdmin)
            return null;

        return DependenciaId;
    }
}
