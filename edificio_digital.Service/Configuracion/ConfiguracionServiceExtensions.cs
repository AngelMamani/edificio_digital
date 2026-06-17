using edificio_digital.Service.Configuracion.Apariencia;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Configuracion;

public static class ConfiguracionServiceExtensions
{
    public static IServiceCollection AddConfiguracionApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IConfiguracionAparienciaService, ConfiguracionAparienciaService>();
        return services;
    }
}
