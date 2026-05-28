namespace edificio_digital.Models.Estructura.Edificios;

public class EdificioListItemDto
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }

    /// <summary>True si existe al menos un piso en este edificio.</summary>
    public bool TienePisos { get; set; }
}
