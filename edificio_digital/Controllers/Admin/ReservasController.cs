using edificio_digital.Models.Common;
using edificio_digital.Models.Reservas.Reservas;
using edificio_digital.Security;
using Microsoft.AspNetCore.Http;
using edificio_digital.Service.Reservas.Reservas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Reservas.Gestion.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class ReservasController(IReservaService reservaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? ambienteId = null,
        [FromQuery] string? estado = null,
        [FromQuery] DateOnly? desde = null,
        [FromQuery] DateOnly? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin && !scope.DependenciaId.HasValue)
            return Forbid();

        var dependenciaFiltro = scope.IsSuperAdmin ? null : scope.DependenciaId;

        var items = await reservaService.ListAsync(
            ambienteId,
            solicitanteId: null,
            dependenciaAmbienteId: dependenciaFiltro,
            estado,
            desde,
            hasta,
            cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var scope = AdminScope.Resolve(User);
        if (!await PuedeVerAsync(id, scope, cancellationToken))
            return NotFound(new { message = "Reserva no encontrada." });

        var item = await reservaService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Reserva no encontrada." });

        return Ok(item);
    }

    [HttpPut("{id:guid}/estado")]
    public async Task<IActionResult> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoReservaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var scope = AdminScope.Resolve(User);
        if (!await PuedeVerAsync(id, scope, cancellationToken))
            return NotFound(new { message = "Reserva no encontrada." });

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await reservaService.CambiarEstadoAdministradorAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Reserva no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    private async Task<bool> PuedeVerAsync(Guid id, AdminScope scope, CancellationToken cancellationToken)
    {
        if (scope.IsSuperAdmin)
            return true;

        if (!scope.DependenciaId.HasValue)
            return false;

        return await reservaService.PuedeGestionarReservaAsync(id, scope.DependenciaId, cancellationToken);
    }
}
