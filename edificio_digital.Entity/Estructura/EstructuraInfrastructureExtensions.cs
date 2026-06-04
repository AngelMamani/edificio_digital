using edificio_digital.Entity.Estructura.Ambientes;
using edificio_digital.Entity.Estructura.Dependencias;
using edificio_digital.Entity.Estructura.Edificios;
using edificio_digital.Entity.Estructura.Pisos;
using edificio_digital.Entity.Estructura.Sedes;
using edificio_digital.Entity.Estructura.TiposEquipo;
using edificio_digital.Entity.Estructura.TiposAmbiente;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Estructura.Edificios;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento;
using edificio_digital.Models.Domain.Estructura.Sedes;
using edificio_digital.Models.Domain.Estructura.TiposEquipo;
using edificio_digital.Models.Domain.Estructura.TiposAmbiente;
using Microsoft.Extensions.DependencyInjection;

namespace edificio_digital.Entity.Estructura;

// Registro DI de repositorios Estructura (solo Infrastructure; sin servicios Application).
public static class EstructuraInfrastructureExtensions
{
    // Registra implementaciones PostgreSQL scoped; una instancia por petición HTTP.
    public static IServiceCollection AddEstructuraRepositories(this IServiceCollection services)
    {
        // Sedes: clase concreta + tres interfaces apuntan al mismo scoped.
        services.AddScoped<PostgreSqlSedeRepository>();
        services.AddScoped<ISedeRepository>(sp => sp.GetRequiredService<PostgreSqlSedeRepository>());
        services.AddScoped<ISedeQueryRepository>(sp => sp.GetRequiredService<PostgreSqlSedeRepository>());
        services.AddScoped<ISedeCommandRepository>(sp => sp.GetRequiredService<PostgreSqlSedeRepository>());

        services.AddScoped<PostgreSqlEdificioRepository>();
        services.AddScoped<IEdificioRepository>(sp => sp.GetRequiredService<PostgreSqlEdificioRepository>());
        services.AddScoped<IEdificioQueryRepository>(sp => sp.GetRequiredService<PostgreSqlEdificioRepository>());
        services.AddScoped<IEdificioCommandRepository>(sp => sp.GetRequiredService<PostgreSqlEdificioRepository>());

        services.AddScoped<PostgreSqlPisoRepository>();
        services.AddScoped<IPisoRepository>(sp => sp.GetRequiredService<PostgreSqlPisoRepository>());
        services.AddScoped<IPisoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlPisoRepository>());
        services.AddScoped<IPisoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlPisoRepository>());

        services.AddScoped<PostgreSqlDependenciaRepository>();
        services.AddScoped<IDependenciaRepository>(sp => sp.GetRequiredService<PostgreSqlDependenciaRepository>());
        services.AddScoped<IDependenciaQueryRepository>(sp => sp.GetRequiredService<PostgreSqlDependenciaRepository>());
        services.AddScoped<IDependenciaCommandRepository>(sp => sp.GetRequiredService<PostgreSqlDependenciaRepository>());

        services.AddScoped<PostgreSqlAmbienteRepository>();
        services.AddScoped<IAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlAmbienteRepository>());
        services.AddScoped<IAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlAmbienteRepository>());
        services.AddScoped<IAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlAmbienteRepository>());

        services.AddScoped<PostgreSqlTipoAmbienteRepository>();
        services.AddScoped<ITipoAmbienteRepository>(sp => sp.GetRequiredService<PostgreSqlTipoAmbienteRepository>());
        services.AddScoped<ITipoAmbienteQueryRepository>(sp => sp.GetRequiredService<PostgreSqlTipoAmbienteRepository>());
        services.AddScoped<ITipoAmbienteCommandRepository>(sp => sp.GetRequiredService<PostgreSqlTipoAmbienteRepository>());

        services.AddScoped<PostgreSqlTipoEquipoRepository>();
        services.AddScoped<ITipoEquipoRepository>(sp => sp.GetRequiredService<PostgreSqlTipoEquipoRepository>());
        services.AddScoped<ITipoEquipoQueryRepository>(sp => sp.GetRequiredService<PostgreSqlTipoEquipoRepository>());
        services.AddScoped<ITipoEquipoCommandRepository>(sp => sp.GetRequiredService<PostgreSqlTipoEquipoRepository>());

        services.AddScoped<PostgreSqlAmbienteEquipamientoRepository>();
        services.AddScoped<IAmbienteEquipamientoRepository>(sp => sp.GetRequiredService<PostgreSqlAmbienteEquipamientoRepository>());

        return services;
    }
}
