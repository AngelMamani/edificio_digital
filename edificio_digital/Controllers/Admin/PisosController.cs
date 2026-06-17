using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Pisos;
using edificio_digital.Security;
using edificio_digital.Service.Estructura.Pisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.Pisos.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class PisosController(IPisoService pisoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? edificioId = null,
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var pisos = await pisoService.ListAsync(edificioId, soloActivos, cancellationToken);
        return Ok(pisos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var piso = await pisoService.GetByIdAsync(id, cancellationToken);
        if (piso is null)
            return NotFound(new { message = "Piso no encontrado." });

        return Ok(piso);
    }

    [HttpPost]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Create(
        [FromBody] CrearPisoRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await pisoService.CreateAsync(request, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.PisoId }, result);
    }

    [HttpPost("sincronizar")]
    public async Task<IActionResult> Sincronizar(
        [FromBody] SincronizarPisosRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await pisoService.SincronizarPisosAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarPisoRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await pisoService.UpdateAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Piso no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Desactivar(Guid id, CancellationToken cancellationToken)
    {
        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await pisoService.SetActivoAsync(id, activo: false, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Piso no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}/permanente")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var result = await pisoService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Piso no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
