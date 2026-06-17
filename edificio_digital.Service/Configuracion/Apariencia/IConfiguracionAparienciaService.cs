using edificio_digital.Models.Configuracion.Apariencia;
using edificio_digital.Models.Domain.Configuracion.Apariencia;

namespace edificio_digital.Service.Configuracion.Apariencia;

public interface IConfiguracionAparienciaService
{
    Task<ConfiguracionAparienciaDto> GetAsync(CancellationToken cancellationToken = default);
    Task<ConfiguracionAparienciaOperationResultDto> GuardarAsync(
        GuardarConfiguracionAparienciaRequestDto request,
        Guid? modificadoPorUsuarioId,
        CancellationToken cancellationToken = default);
    Task<ConfiguracionAparienciaOperationResultDto> RestablecerAsync(
        Guid? modificadoPorUsuarioId,
        CancellationToken cancellationToken = default);
}
