// Adaptador HTTP (Presentation): expone casos de uso de Sedes vía REST.
// No contiene reglas de negocio; delega en ISedeService (Application).
using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Sedes;
using edificio_digital.Security;
using edificio_digital.Service.Estructura.Sedes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.Sedes.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class SedesController(ISedeService sedeService) : ControllerBase
{
    // GET /api/admin/estructura/sedes?soloActivas=false
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var sedes = await sedeService.ListAsync(soloActivas, cancellationToken);
        return Ok(sedes);
    }

    // GET /api/admin/estructura/sedes/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var sede = await sedeService.GetByIdAsync(id, cancellationToken);
        if (sede is null)
            return NotFound(new { message = "Sede no encontrada." });

        return Ok(sede);
    }

    // POST /api/admin/estructura/sedes
    [HttpPost]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Create(
        [FromBody] CrearSedeRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await sedeService.CreateAsync(request, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.SedeId }, result);
    }

    // PUT /api/admin/estructura/sedes/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarSedeRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await sedeService.UpdateAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Sede no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    // DELETE /api/admin/estructura/sedes/{id} — baja lógica (activo = false).
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> Desactivar(Guid id, CancellationToken cancellationToken)
    {
        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await sedeService.SetActivoAsync(id, activo: false, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Sede no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    // DELETE /api/admin/estructura/sedes/{id}/permanente — borrado físico en PostgreSQL.
    [HttpDelete("{id:guid}/permanente")]
    [Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var result = await sedeService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Sede no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
