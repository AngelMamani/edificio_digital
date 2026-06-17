// Adaptador HTTP (Presentation): expone casos de uso de franjas horarias vía REST.
// No contiene reglas de negocio; delega en IFranjaHorariaService (Application).
using edificio_digital.Models.Common;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;
using edificio_digital.Service.Disponibilidad.FranjasHorarias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Disponibilidad.FranjasHorarias.Group)]
[Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
public class FranjasHorariasController(IFranjaHorariaService franjaHorariaService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? diaSemana,
        CancellationToken cancellationToken)
    {
        var franjas = await franjaHorariaService.ListAsync(diaSemana, cancellationToken);
        return Ok(franjas);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var franja = await franjaHorariaService.GetByIdAsync(id, cancellationToken);
        if (franja is null)
            return NotFound(new { message = "Horario de reserva no encontrado." });

        return Ok(franja);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CrearFranjaHorariaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await franjaHorariaService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.FranjaHorariaId }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await franjaHorariaService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Horario de reserva no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await franjaHorariaService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message == "Horario de reserva no encontrado.")
                return NotFound(result);

            return BadRequest(result);
        }

        return Ok(result);
    }
}
