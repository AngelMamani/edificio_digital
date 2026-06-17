using edificio_digital.Service.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Service.Disponibilidad.FranjasHorarias;
using edificio_digital.Service.Disponibilidad.HorarioReserva;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Disponibilidad;

// Registro de casos de uso del módulo disponibilidad (solo Application).
public static class DisponibilidadServiceExtensions
{
    public static IServiceCollection AddDisponibilidadApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IFranjaHorariaService, FranjaHorariaService>();
        services.AddScoped<IDisponibilidadAmbienteService, DisponibilidadAmbienteService>();
        services.AddScoped<IHorarioReservaConsultaService, HorarioReservaConsultaService>();
        return services;
    }
}
