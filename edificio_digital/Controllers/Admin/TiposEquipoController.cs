using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.TiposEquipo;
using edificio_digital.Security;
using edificio_digital.Service.Estructura.TiposEquipo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.TiposEquipo.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class TiposEquipoController(ITipoEquipoService tipoEquipoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken = default)
    {
        var items = await tipoEquipoService.ListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await tipoEquipoService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Tipo de equipo no encontrado." });

        return Ok(item);
    }

    [HttpPost]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Create(
        [FromBody] CrearTipoEquipoRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await tipoEquipoService.CreateAsync(request, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.TipoEquipoId }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarTipoEquipoRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await tipoEquipoService.UpdateAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Tipo de equipo no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}/permanente")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var result = await tipoEquipoService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Tipo de equipo no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
