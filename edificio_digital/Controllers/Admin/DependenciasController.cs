using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Dependencias;
using edificio_digital.Service.Estructura.Dependencias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Estructura.Dependencias.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class DependenciasController(IDependenciaService dependenciaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? sedeId = null,
        [FromQuery] bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var items = await dependenciaService.ListAsync(sedeId, soloActivas, cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await dependenciaService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Dependencia no encontrada." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CrearDependenciaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await dependenciaService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.DependenciaId }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarDependenciaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await dependenciaService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Dependencia no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}/permanente")]
    public async Task<IActionResult> EliminarPermanente(Guid id, CancellationToken cancellationToken)
    {
        var result = await dependenciaService.DeletePermanentlyAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Dependencia no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
