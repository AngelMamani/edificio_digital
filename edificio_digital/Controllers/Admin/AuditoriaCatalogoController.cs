using edificio_digital.Models.Common;
using edificio_digital.Security;
using edificio_digital.Service.Auditoria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Auditoria.Catalogo.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class AuditoriaCatalogoController(IAuditoriaCatalogoService auditoriaCatalogoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int limite = 100,
        CancellationToken cancellationToken = default)
    {
        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin && !scope.DependenciaId.HasValue)
            return Forbid();

        var dependenciaFiltro = scope.IsSuperAdmin ? null : scope.DependenciaId;

        var items = await auditoriaCatalogoService.ListCambiosRecientesAsync(
            limite,
            dependenciaFiltro,
            cancellationToken);

        return Ok(items);
    }
}
