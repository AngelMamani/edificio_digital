using edificio_digital.Models.Common;
using edificio_digital.Service.Disponibilidad.HorarioReserva;
using edificio_digital.Service.Estructura.Ambientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Solicitante;

[ApiController]
[Route(AppConstants.ApiRoutes.Solicitante.Ambientes.Group)]
[Authorize(Policy = AppConstants.Policies.SolicitanteOnly)]
public class AmbientesController(
    IAmbienteService ambienteService,
    IHorarioReservaConsultaService horarioReservaConsulta) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var items = await ambienteService.ListAsync(soloPublicables: true, cancellationToken: cancellationToken);
        return Ok(items);
    }

    [HttpGet("{ambienteId:guid}/horario-reserva")]
    public async Task<IActionResult> HorarioReserva(
        Guid ambienteId,
        [FromQuery] DateOnly fecha,
        CancellationToken cancellationToken)
    {
        if (fecha == default)
            return BadRequest(new { message = "La fecha es obligatoria." });

        var resultado = await horarioReservaConsulta.ConsultarAsync(ambienteId, fecha, cancellationToken);
        return Ok(resultado);
    }
}
