namespace edificio_digital.Models.Seguridad.Permisos;

public class PermisoDetailDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Recurso { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
}
