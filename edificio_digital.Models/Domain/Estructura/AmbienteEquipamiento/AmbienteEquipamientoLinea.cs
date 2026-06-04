namespace edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento;

/// <summary>Inventario de un tipo de equipo en un ambiente (cantidad agregada).</summary>
public class AmbienteEquipamientoLinea
{
    public Guid AmbienteId { get; set; }
    public Guid TipoEquipoId { get; set; }
    public int Cantidad { get; set; }

    public string? Validar()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (TipoEquipoId == Guid.Empty)
            return "El tipo de equipo es obligatorio.";

        if (Cantidad < 1)
            return "La cantidad debe ser al menos 1.";

        if (Cantidad > 10000)
            return "La cantidad no puede superar 10000.";

        return null;
    }
}
