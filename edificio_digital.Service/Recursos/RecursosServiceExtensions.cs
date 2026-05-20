using edificio_digital.Service.Recursos.BloqueosAmbiente;
using edificio_digital.Service.Recursos.Equipos;
using edificio_digital.Service.Recursos.HistorialTipoAmbiente;
using edificio_digital.Service.Recursos.HistorialUsoEquipo;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Recursos;

// Registro de casos de uso del esquema recursos (solo Application).
public static class RecursosServiceExtensions
{
    public static IServiceCollection AddRecursosApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEquipoService, EquipoService>();
        services.AddScoped<IHistorialTipoAmbienteService, HistorialTipoAmbienteService>();
        services.AddScoped<IBloqueoAmbienteService, BloqueoAmbienteService>();
        services.AddScoped<IHistorialUsoEquipoService, HistorialUsoEquipoService>();
        return services;
    }
}
