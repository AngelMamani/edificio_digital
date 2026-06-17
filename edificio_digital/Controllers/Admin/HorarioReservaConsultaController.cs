using edificio_digital.Models.Common;
using edificio_digital.Service.Disponibilidad.HorarioReserva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Disponibilidad.HorarioReserva.Consulta)]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
public class HorarioReservaConsultaController(IHorarioReservaConsultaService horarioReservaConsulta) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Consultar(
        [FromQuery] Guid ambienteId,
        [FromQuery] DateOnly fecha,
        CancellationToken cancellationToken)
    {
        if (ambienteId == Guid.Empty)
            return BadRequest(new { message = "El ambiente es obligatorio." });

        if (fecha == default)
            return BadRequest(new { message = "La fecha es obligatoria." });

        var resultado = await horarioReservaConsulta.ConsultarAsync(ambienteId, fecha, cancellationToken);
        return Ok(resultado);
    }
}
