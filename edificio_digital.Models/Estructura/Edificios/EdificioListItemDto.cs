namespace edificio_digital.Models.Estructura.Edificios;

public class EdificioListItemDto
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int TotalPisos { get; set; }
    public bool Activo { get; set; }

    /// <summary>True si existe al menos un piso en este edificio.</summary>
    public bool TienePisos { get; set; }

    /// <summary>True si algún piso del edificio tiene ambientes (bloquea borrado del edificio).</summary>
    public bool TieneAmbientes { get; set; }
}
