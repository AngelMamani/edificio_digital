// Adaptador HTTP (Presentation): expone casos de uso de Edificios vía REST.
using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Security;
using edificio_digital.Service.Estructura.Edificios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.Edificios.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class EdificiosController(IEdificioService edificioService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? sedeId = null,
        [FromQuery] bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var edificios = await edificioService.ListAsync(sedeId, soloActivos, cancellationToken);
        return Ok(edificios);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var edificio = await edificioService.GetByIdAsync(id, cancellationToken);
        if (edificio is null)
            return NotFound(new { message = "Edificio no encontrado." });

        return Ok(edificio);
    }

    [HttpPost]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Create(
        [FromBody] CrearEdificioRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await edificioService.CreateAsync(request, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.EdificioId }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarEdificioRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await edificioService.UpdateAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Edificio no encontrado.")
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
        var result = await edificioService.SetActivoAsync(id, activo: false, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Edificio no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}/permanente")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var result = await edificioService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Edificio no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
