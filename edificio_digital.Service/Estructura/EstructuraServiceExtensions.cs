using edificio_digital.Service.Estructura.Ambientes;
using edificio_digital.Service.Estructura.Dependencias;
using edificio_digital.Service.Estructura.Edificios;
using edificio_digital.Service.Estructura.Pisos;
using edificio_digital.Service.Estructura.Sedes;
using edificio_digital.Service.Estructura.TiposAmbiente;
using edificio_digital.Service.Estructura.TiposEquipo;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Estructura;

// Registro de casos de uso de Estructura (solo Application). El host llama esto junto con repos en Infrastructure.
public static class EstructuraServiceExtensions
{
    public static IServiceCollection AddEstructuraApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ISedeService, SedeService>();
        services.AddScoped<IEdificioService, EdificioService>();
        services.AddScoped<IPisoService, PisoService>();
        services.AddScoped<IDependenciaService, DependenciaService>();
        services.AddScoped<IAmbienteService, AmbienteService>();
        services.AddScoped<ITipoAmbienteService, TipoAmbienteService>();
        services.AddScoped<ITipoEquipoService, TipoEquipoService>();
        return services;
    }
}
