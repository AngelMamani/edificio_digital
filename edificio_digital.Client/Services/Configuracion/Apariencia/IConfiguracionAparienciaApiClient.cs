using edificio_digital.Models.Configuracion.Apariencia;

namespace edificio_digital.Client.Services.Configuracion.Apariencia;

public interface IConfiguracionAparienciaApiClient
{
    Task<ConfiguracionAparienciaDto?> GetPublicAsync(CancellationToken cancellationToken = default);

    Task<ConfiguracionAparienciaOperationResultDto> GuardarAsync(
        GuardarConfiguracionAparienciaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ConfiguracionAparienciaOperationResultDto> RestablecerAsync(
        CancellationToken cancellationToken = default);
}
