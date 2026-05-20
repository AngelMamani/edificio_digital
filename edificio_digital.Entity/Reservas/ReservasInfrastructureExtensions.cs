using edificio_digital.Entity.Reservas.HistorialUsoAmbiente;
using edificio_digital.Entity.Reservas.PrioridadesReserva;
using edificio_digital.Entity.Reservas.Reservas;
using edificio_digital.Entity.Reservas.ReservasCalendarioDia;
using edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;
using edificio_digital.Models.Domain.Reservas.PrioridadesReserva;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Reservas;

public static class ReservasInfrastructureExtensions
{
    public static IServiceCollection AddReservasRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlPrioridadReservaRepository>();
        services.AddScoped<IPrioridadReservaRepository>(sp => sp.GetRequiredService<PostgreSqlPrioridadReservaRepository>());
        services.AddScoped<IPrioridadReservaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlPrioridadReservaRepository>());
        services.AddScoped<IPrioridadReservaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlPrioridadReservaRepository>());

        services.AddScoped<PostgreSqlReservaRepository>();
        services.AddScoped<IReservaRepository>(sp => sp.GetRequiredService<PostgreSqlReservaRepository>());
        services.AddScoped<IReservaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlReservaRepository>());
        services.AddScoped<IReservaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlReservaRepository>());

        services.AddScoped<PostgreSqlReservaCalendarioDiaRepository>();
        services.AddScoped<IReservaCalendarioDiaRepository>(sp => sp.GetRequiredService<PostgreSqlReservaCalendarioDiaRepository>());
        services.AddScoped<IReservaCalendarioDiaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlReservaCalendarioDiaRepository>());
        services.AddScoped<IReservaCalendarioDiaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlReservaCalendarioDiaRepository>());

        services.AddScoped<PostgreSqlHistorialUsoAmbienteRepository>();
        services.AddScoped<IHistorialUsoAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoAmbienteRepository>());
        services.AddScoped<IHistorialUsoAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoAmbienteRepository>());
        services.AddScoped<IHistorialUsoAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoAmbienteRepository>());

        return services;
    }
}
