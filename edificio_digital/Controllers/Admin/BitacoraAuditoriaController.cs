using edificio_digital.Models.Common;
using edificio_digital.Security;
using edificio_digital.Service.Auditoria.BitacoraAuditoria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Auditoria.Bitacora.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class BitacoraAuditoriaController(IBitacoraAuditoriaService bitacoraService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? tabla = null,
        [FromQuery] Guid? actorUsuarioId = null,
        [FromQuery] DateTime? desde = null,
        [FromQuery] DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin && !scope.DependenciaId.HasValue)
            return Forbid();

        var dependenciaFiltro = scope.IsSuperAdmin ? null : scope.DependenciaId;

        var items = await bitacoraService.ListAsync(
            tabla,
            actorUsuarioId,
            dependenciaFiltro,
            desde,
            hasta,
            cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin && !scope.DependenciaId.HasValue)
            return Forbid();

        if (!scope.IsSuperAdmin &&
            !await bitacoraService.PerteneceADependenciaAsync(id, scope.DependenciaId!.Value, cancellationToken))
            return NotFound(new { message = "Registro de auditoría no encontrado." });

        var item = await bitacoraService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Registro de auditoría no encontrado." });

        return Ok(item);
    }
}
