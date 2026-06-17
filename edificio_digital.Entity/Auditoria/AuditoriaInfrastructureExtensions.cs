using edificio_digital.Entity.Auditoria.BitacoraAuditoria;
using edificio_digital.Entity.Auditoria.HistorialConfiguracion;
using edificio_digital.Entity.Auditoria.HistorialLogin;
using edificio_digital.Entity.Auditoria.HistorialMovimientoGlobal;
using edificio_digital.Models.Domain.Auditoria;
using edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;
using edificio_digital.Models.Domain.Auditoria.HistorialLogin;
using edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Auditoria;

public static class AuditoriaInfrastructureExtensions
{
    public static IServiceCollection AddAuditoriaRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlBitacoraAuditoriaRepository>();
        services.AddScoped<IBitacoraAuditoriaRepository>(sp => sp.GetRequiredService<PostgreSqlBitacoraAuditoriaRepository>());
        services.AddScoped<IBitacoraAuditoriaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlBitacoraAuditoriaRepository>());
        services.AddScoped<IBitacoraAuditoriaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlBitacoraAuditoriaRepository>());

        services.AddScoped<PostgreSqlHistorialLoginRepository>();
        services.AddScoped<IHistorialLoginRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialLoginRepository>());
        services.AddScoped<IHistorialLoginQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialLoginRepository>());
        services.AddScoped<IHistorialLoginCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialLoginRepository>());

        services.AddScoped<PostgreSqlHistorialConfiguracionRepository>();
        services.AddScoped<IHistorialConfiguracionRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialConfiguracionRepository>());
        services.AddScoped<IHistorialConfiguracionQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialConfiguracionRepository>());
        services.AddScoped<IHistorialConfiguracionCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialConfiguracionRepository>());

        services.AddScoped<PostgreSqlHistorialMovimientoGlobalRepository>();
        services.AddScoped<IHistorialMovimientoGlobalRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialMovimientoGlobalRepository>());
        services.AddScoped<IHistorialMovimientoGlobalQueryRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialMovimientoGlobalRepository>());
        services.AddScoped<IHistorialMovimientoGlobalCommandRepository>(sp => sp.GetRequiredService<PostgreSqlHistorialMovimientoGlobalRepository>());

        services.AddScoped<PostgreSqlAuditoriaCatalogoRepository>();
        services.AddScoped<IAuditoriaCatalogoRepository>(sp => sp.GetRequiredService<PostgreSqlAuditoriaCatalogoRepository>());

        return services;
    }
}
