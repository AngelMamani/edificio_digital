using edificio_digital.Models.Common;
using edificio_digital.Models.Configuracion.Apariencia;
using edificio_digital.Security;
using edificio_digital.Service.Configuracion.Apariencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Admin;

[ApiController]
[Route(AppConstants.ApiRoutes.Configuracion.Apariencia.Group)]
[Authorize(Policy = AppConstants.Policies.SuperAdminOnly)]
public class ConfiguracionAparienciaController(IConfiguracionAparienciaService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var config = await service.GetAsync(cancellationToken);
        return Ok(config);
    }

    [HttpPut]
    public async Task<IActionResult> Guardar(
        [FromBody] GuardarConfiguracionAparienciaRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var actorId = HttpContext.CrearContextoAuditoria(User).ActorUsuarioId;
        var result = await service.GuardarAsync(request, actorId, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("restablecer")]
    public async Task<IActionResult> Restablecer(CancellationToken cancellationToken)
    {
        var actorId = HttpContext.CrearContextoAuditoria(User).ActorUsuarioId;
        var result = await service.RestablecerAsync(actorId, cancellationToken);
        return Ok(result);
    }
}
