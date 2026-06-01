namespace edificio_digital.Models.Estructura.Sedes;

public class SedeListItemDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public bool Activo { get; set; }

    /// <summary>True si existe al menos un edificio (activo o inactivo) en esta sede.</summary>
    public bool TieneEdificios { get; set; }
    
}
