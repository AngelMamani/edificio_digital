using edificio_digital.Entity.Seguridad.Permisos;
using edificio_digital.Entity.Seguridad.Roles;
using edificio_digital.Entity.Seguridad.RolesPermisos;
using edificio_digital.Entity.Seguridad.UsuariosRoles;
using edificio_digital.Models.Domain.Seguridad.Permisos;
using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Domain.Seguridad.RolesPermisos;
using edificio_digital.Models.Domain.Seguridad.UsuariosRoles;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Seguridad;

// Registro DI de repositorios Seguridad (solo Infrastructure; sin servicios Application).
public static class SeguridadInfrastructureExtensions
{
    public static IServiceCollection AddSeguridadRepositories(this IServiceCollection services)
    {
        services.AddScoped<PostgreSqlRolRepository>();
        services.AddScoped<IRolRepository>(sp => sp.GetRequiredService<PostgreSqlRolRepository>());
        services.AddScoped<IRolQueryRepository>(sp => sp.GetRequiredService<PostgreSqlRolRepository>());
        services.AddScoped<IRolCommandRepository>(sp => sp.GetRequiredService<PostgreSqlRolRepository>());

        services.AddScoped<PostgreSqlPermisoRepository>();
        services.AddScoped<IPermisoRepository>(sp => sp.GetRequiredService<PostgreSqlPermisoRepository>());
        services.AddScoped<IPermisoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlPermisoRepository>());
        services.AddScoped<IPermisoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlPermisoRepository>());

        services.AddScoped<PostgreSqlRolPermisoRepository>();
        services.AddScoped<IRolPermisoRepository>(sp => sp.GetRequiredService<PostgreSqlRolPermisoRepository>());
        services.AddScoped<IRolPermisoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlRolPermisoRepository>());
        services.AddScoped<IRolPermisoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlRolPermisoRepository>());

        services.AddScoped<PostgreSqlUsuarioRolRepository>();
        services.AddScoped<IUsuarioRolRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRolRepository>());
        services.AddScoped<IUsuarioRolQueryRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRolRepository>());
        services.AddScoped<IUsuarioRolCommandRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRolRepository>());

        return services;
    }
}
