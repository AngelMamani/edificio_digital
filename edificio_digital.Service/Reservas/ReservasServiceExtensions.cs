using edificio_digital.Service.Reservas.HistorialUsoAmbiente;
using edificio_digital.Service.Reservas.PrioridadesReserva;
using edificio_digital.Service.Reservas.Reservas;
using edificio_digital.Service.Reservas.ReservasCalendarioDia;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Reservas;

// Registro de casos de uso del módulo reservas (solo Application).
public static class ReservasServiceExtensions
{
    public static IServiceCollection AddReservasApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPrioridadReservaService, PrioridadReservaService>();
        services.AddScoped<IReservaService, ReservaService>();
        services.AddScoped<IReservaCalendarioDiaService, ReservaCalendarioDiaService>();
        services.AddScoped<IHistorialUsoAmbienteService, HistorialUsoAmbienteService>();
        return services;
    }
}
