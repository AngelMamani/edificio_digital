using edificio_digital.Service.Seguridad.Permisos;
using edificio_digital.Service.Seguridad.Roles;
using edificio_digital.Service.Seguridad.RolesPermisos;
using edificio_digital.Service.Seguridad.UsuariosRoles;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Service.Seguridad;

// Registro de casos de uso de Seguridad (solo Application).
public static class SeguridadServiceExtensions
{
    public static IServiceCollection AddSeguridadApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<IPermisoService, PermisoService>();
        services.AddScoped<IRolPermisoService, RolPermisoService>();
        services.AddScoped<IUsuarioRolService, UsuarioRolService>();
        return services;
    }
}
