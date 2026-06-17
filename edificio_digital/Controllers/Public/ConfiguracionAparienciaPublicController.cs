using edificio_digital.Models.Common;
using edificio_digital.Service.Configuracion.Apariencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace edificio_digital.Controllers.Public;

[ApiController]
[Route(AppConstants.ApiRoutes.Publico.Configuracion.Apariencia)]
[AllowAnonymous]
public class ConfiguracionAparienciaPublicController(IConfiguracionAparienciaService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var config = await service.GetAsync(cancellationToken);
        return Ok(config);
    }
}
