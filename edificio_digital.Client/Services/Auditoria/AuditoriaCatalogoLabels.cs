using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Client.Services.Auditoria;

public static class AuditoriaCatalogoLabels
{
    public static string FormatearEntidad(string entidad) => entidad.ToLowerInvariant() switch
    {
        AuditoriaCatalogoEntidades.Sedes => "Sedes",
        AuditoriaCatalogoEntidades.Edificios => "Edificios",
        AuditoriaCatalogoEntidades.Pisos => "Pisos",
        AuditoriaCatalogoEntidades.Dependencias => "Dependencias",
        AuditoriaCatalogoEntidades.TiposAmbiente => "Tipos de ambiente",
        AuditoriaCatalogoEntidades.TiposEquipo => "Tipos de equipo",
        AuditoriaCatalogoEntidades.Ambientes => "Ambientes",
        _ => entidad
    };
}
