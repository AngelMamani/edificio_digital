using edificio_digital.Models.Common;
using edificio_digital.Models.Reservas.Reservas;
using edificio_digital.Security;
using edificio_digital.Service.Reservas.Reservas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace edificio_digital.Controllers.Solicitante;

[ApiController]
[Route(AppConstants.ApiRoutes.Solicitante.Reservas.Group)]
[Authorize(Policy = AppConstants.Policies.SolicitanteOnly)]
public class ReservasController(IReservaService reservaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? estado = null,
        CancellationToken cancellationToken = default)
    {
        var userId = ObtenerUserId();
        if (userId is null)
            return Unauthorized();

        var items = await reservaService.ListAsync(
            solicitanteId: userId,
            estado: estado,
            cancellationToken: cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userId = ObtenerUserId();
        if (userId is null)
            return Unauthorized();

        var item = await reservaService.GetByIdAsync(id, cancellationToken);
        if (item is null || item.SolicitanteId != userId)
            return NotFound(new { message = "Reserva no encontrada." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CrearReservaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var userId = ObtenerUserId();
        if (userId is null)
            return Unauthorized();

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await reservaService.CreateAsync(request, userId.Value, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.ReservaId }, result);
    }

    [HttpPost("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        var userId = ObtenerUserId();
        if (userId is null)
            return Unauthorized();

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await reservaService.CancelarPorSolicitanteAsync(id, userId.Value, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Reserva no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    private Guid? ObtenerUserId()
    {
        var raw = User.FindFirst(AppConstants.Claims.UserId)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
