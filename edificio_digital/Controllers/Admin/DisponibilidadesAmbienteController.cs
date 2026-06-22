using edificio_digital.Models.Common;
using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Service.Disponibilidad.DisponibilidadesAmbiente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Disponibilidad.DisponibilidadesAmbiente.Group)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class DisponibilidadesAmbienteController(IDisponibilidadAmbienteService disponibilidadService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? ambienteId,
        [FromQuery] Guid? franjaHorariaId,
        [FromQuery] bool soloDisponibles = false,
        [FromQuery] DateOnly? vigenteEn = null,
        CancellationToken cancellationToken = default)
    {
        var items = await disponibilidadService.ListAsync(
            ambienteId,
            franjaHorariaId,
            soloDisponibles,
            vigenteEn,
            cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await disponibilidadService.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound(new { message = "Disponibilidad no encontrada." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CrearDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await disponibilidadService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.DisponibilidadAmbienteId }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await disponibilidadService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Disponibilidad no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPatch("{id:guid}/disponible")]
    public async Task<IActionResult> SetDisponible(
        Guid id,
        [FromBody] SetDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await disponibilidadService.SetDisponibleAsync(id, request.Disponible, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Disponibilidad no encontrada.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("vincular-franjas-catalogo")]
    public async Task<IActionResult> VincularFranjasCatalogo(
        [FromQuery] Guid ambienteId,
        CancellationToken cancellationToken)
    {
        if (ambienteId == Guid.Empty)
            return BadRequest(new { message = "El ambiente es obligatorio." });

        var result = await disponibilidadService.VincularFranjasCatalogoAsync(ambienteId, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
