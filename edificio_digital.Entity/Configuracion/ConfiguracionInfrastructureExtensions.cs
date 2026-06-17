using edificio_digital.Entity.Configuracion;
using edificio_digital.Models.Domain.Configuracion.Apariencia;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Configuracion;

public static class ConfiguracionInfrastructureExtensions
{
    public static IServiceCollection AddConfiguracionRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlConfiguracionAparienciaRepository>();
        services.AddScoped<IConfiguracionAparienciaRepository>(
            sp => sp.GetRequiredService<PostgreSqlConfiguracionAparienciaRepository>());
        return services;
    }
}
