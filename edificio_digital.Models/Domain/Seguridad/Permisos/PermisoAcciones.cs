namespace edificio_digital.Models.Domain.Seguridad.Permisos;

// Acciones típicas sobre un recurso (catálogo de referencia; Application puede ampliar).
public static class PermisoAcciones
{
    public const string Consultar = "CONSULTAR";
    public const string Crear = "CREAR";
    public const string Actualizar = "ACTUALIZAR";
    public const string Eliminar = "ELIMINAR";
    public const string Aprobar = "APROBAR";
}
