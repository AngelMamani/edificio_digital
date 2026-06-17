using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Security;
using edificio_digital.Service.Estructura.Ambientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.Ambientes.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class AmbientesController(IAmbienteService ambienteService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? pisoId = null,
        [FromQuery] Guid? dependenciaId = null,
        [FromQuery] bool soloPublicables = false,
        CancellationToken cancellationToken = default)
    {
        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin && !scope.DependenciaId.HasValue)
            return Forbid();

        dependenciaId = scope.ForzarFiltroDependencia(dependenciaId);

        var items = await ambienteService.ListAsync(pisoId, dependenciaId, soloPublicables, cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var scope = AdminScope.Resolve(User);
        var item = await ambienteService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Ambiente no encontrado." });

        if (!scope.PuedeAccederDependencia(item.DependenciaId))
            return NotFound(new { message = "Ambiente no encontrado." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CrearAmbienteRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var scope = AdminScope.Resolve(User);
        if (!scope.IsSuperAdmin)
        {
            if (!scope.DependenciaId.HasValue)
                return Forbid();

            request.DependenciaId = scope.DependenciaId.Value;
        }

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await ambienteService.CreateAsync(request, auditoria, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.AmbienteId }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarAmbienteRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var scope = AdminScope.Resolve(User);
        var existente = await ambienteService.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return NotFound(new { message = "Ambiente no encontrado." });

        if (!scope.PuedeAccederDependencia(existente.DependenciaId))
            return NotFound(new { message = "Ambiente no encontrado." });

        if (!scope.IsSuperAdmin && scope.DependenciaId.HasValue)
            request.DependenciaId = scope.DependenciaId.Value;

        var auditoria = HttpContext.CrearContextoAuditoria(User);
        var result = await ambienteService.UpdateAsync(id, request, auditoria, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Ambiente no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}/permanente")]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var scope = AdminScope.Resolve(User);
        var existente = await ambienteService.GetByIdAsync(id, cancellationToken);
        if (existente is null)
            return NotFound(new { message = "Ambiente no encontrado." });

        if (!scope.PuedeAccederDependencia(existente.DependenciaId))
            return NotFound(new { message = "Ambiente no encontrado." });

        var result = await ambienteService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Ambiente no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
