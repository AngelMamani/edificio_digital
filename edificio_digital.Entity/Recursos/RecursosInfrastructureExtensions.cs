using edificio_digital.Entity.Recursos.BloqueosAmbiente;
using edificio_digital.Entity.Recursos.Equipos;
using edificio_digital.Entity.Recursos.HistorialTipoAmbiente;
using edificio_digital.Entity.Recursos.HistorialUsoEquipo;
using edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;
using edificio_digital.Models.Domain.Recursos.Equipos;
using edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;
using edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Recursos;

public static class RecursosInfrastructureExtensions
{
    public static IServiceCollection AddRecursosRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlEquipoRepository>();
        services.AddScoped<IEquipoRepository>(sp => sp.GetRequiredService<PostgreSqlEquipoRepository>());
        services.AddScoped<IEquipoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlEquipoRepository>());
        services.AddScoped<IEquipoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlEquipoRepository>());

        services.AddScoped<PostgreSqlBloqueoAmbienteRepository>();
        services.AddScoped<IBloqueoAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlBloqueoAmbienteRepository>());
        services.AddScoped<IBloqueoAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlBloqueoAmbienteRepository>());
        services.AddScoped<IBloqueoAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlBloqueoAmbienteRepository>());

        services.AddScoped<PostgreSqlHistorialTipoAmbienteRepository>();
        services.AddScoped<IHistorialTipoAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialTipoAmbienteRepository>());
        services.AddScoped<IHistorialTipoAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialTipoAmbienteRepository>());
        services.AddScoped<IHistorialTipoAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialTipoAmbienteRepository>());

        services.AddScoped<PostgreSqlHistorialUsoEquipoRepository>();
        services.AddScoped<IHistorialUsoEquipoRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoEquipoRepository>());
        services.AddScoped<IHistorialUsoEquipoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoEquipoRepository>());
        services.AddScoped<IHistorialUsoEquipoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialUsoEquipoRepository>());

        return services;
    }
}
