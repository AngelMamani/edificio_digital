using edificio_digital.Models.Configuracion.Apariencia;
using edificio_digital.Models.Domain.Configuracion.Apariencia;
using DomainConfig = edificio_digital.Models.Domain.Configuracion.Apariencia.ConfiguracionAparienciaInstitucional;

namespace edificio_digital.Service.Configuracion.Apariencia;

public class ConfiguracionAparienciaService(IConfiguracionAparienciaRepository repository) : IConfiguracionAparienciaService
{
    public async Task<ConfiguracionAparienciaDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var actual = await repository.GetAsync(cancellationToken);
        return ToDto(actual ?? DomainConfig.CrearPorDefecto());
    }

    public async Task<ConfiguracionAparienciaOperationResultDto> GuardarAsync(
        GuardarConfiguracionAparienciaRequestDto request,
        Guid? modificadoPorUsuarioId,
        CancellationToken cancellationToken = default)
    {
        var config = MapFromRequest(request);
        try
        {
            config.Validar();
        }
        catch (Exception ex)
        {
            return new ConfiguracionAparienciaOperationResultDto
            {
                IsSuccess = false,
                Message = ex.Message
            };
        }

        config.ModificadoEn = DateTime.UtcNow;
        config.ModificadoPorUsuarioId = modificadoPorUsuarioId;
        await repository.UpsertAsync(config, cancellationToken);

        return new ConfiguracionAparienciaOperationResultDto
        {
            IsSuccess = true,
            Message = "Configuración de apariencia guardada.",
            Configuracion = ToDto(config)
        };
    }

    public async Task<ConfiguracionAparienciaOperationResultDto> RestablecerAsync(
        Guid? modificadoPorUsuarioId,
        CancellationToken cancellationToken = default)
    {
        var config = DomainConfig.CrearPorDefecto();
        config.ModificadoEn = DateTime.UtcNow;
        config.ModificadoPorUsuarioId = modificadoPorUsuarioId;
        await repository.UpsertAsync(config, cancellationToken);

        return new ConfiguracionAparienciaOperationResultDto
        {
            IsSuccess = true,
            Message = "Apariencia restablecida a valores UNAMAD.",
            Configuracion = ToDto(config)
        };
    }

    private static DomainConfig MapFromRequest(GuardarConfiguracionAparienciaRequestDto request) => new()
    {
        Id = DomainConfig.IdInstitucional,
        DarkMode = request.DarkMode,
        ButtonPrimary = request.ButtonPrimary,
        ButtonHover = request.ButtonHover,
        TableHeaderBg = request.TableHeaderBg,
        TableHeaderText = request.TableHeaderText,
        TableRowStripe = request.TableRowStripe,
        TableRowHover = request.TableRowHover,
        SurfaceBg = request.SurfaceBg
    };

    private static ConfiguracionAparienciaDto ToDto(DomainConfig c) => new()
    {
        DarkMode = c.DarkMode,
        ButtonPrimary = c.ButtonPrimary,
        ButtonHover = c.ButtonHover,
        TableHeaderBg = c.TableHeaderBg,
        TableHeaderText = c.TableHeaderText,
        TableRowStripe = c.TableRowStripe,
        TableRowHover = c.TableRowHover,
        SurfaceBg = c.SurfaceBg,
        ModificadoEn = c.ModificadoEn
    };
}
