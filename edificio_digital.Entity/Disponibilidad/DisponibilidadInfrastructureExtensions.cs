using edificio_digital.Entity.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Entity.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Disponibilidad;

public static class DisponibilidadInfrastructureExtensions
{
    public static IServiceCollection AddDisponibilidadRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlFranjaHorariaRepository>();
        services.AddScoped<IFranjaHorariaRepository>(sp => sp.GetRequiredService<PostgreSqlFranjaHorariaRepository>());
        services.AddScoped<IFranjaHorariaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlFranjaHorariaRepository>());
        services.AddScoped<IFranjaHorariaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlFranjaHorariaRepository>());

        services.AddScoped<PostgreSqlDisponibilidadAmbienteRepository>();
        services.AddScoped<IDisponibilidadAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlDisponibilidadAmbienteRepository>());
        services.AddScoped<IDisponibilidadAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlDisponibilidadAmbienteRepository>());
        services.AddScoped<IDisponibilidadAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlDisponibilidadAmbienteRepository>());

        return services;
    }
}
