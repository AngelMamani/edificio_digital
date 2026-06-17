using edificio_digital.Service.Auditoria.BitacoraAuditoria;
using edificio_digital.Service.Auditoria.HistorialConfiguracion;
using edificio_digital.Service.Auditoria.HistorialLogin;
using edificio_digital.Service.Auditoria.HistorialMovimientoGlobal;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Auditoria;

// Registro de casos de uso del módulo auditoría (solo Application).
public static class AuditoriaServiceExtensions
{
    public static IServiceCollection AddAuditoriaApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IBitacoraAuditoriaService, BitacoraAuditoriaService>();
        services.AddScoped<IHistorialLoginService, HistorialLoginService>();
        services.AddScoped<IHistorialConfiguracionService, HistorialConfiguracionService>();
        services.AddScoped<IHistorialMovimientoGlobalService, HistorialMovimientoGlobalService>();
        services.AddScoped<IAuditoriaCatalogoService, AuditoriaCatalogoService>();
        return services;
    }
}
