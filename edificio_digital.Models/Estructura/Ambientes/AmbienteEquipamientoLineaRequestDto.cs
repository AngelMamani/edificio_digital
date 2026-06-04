using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Estructura.Ambientes;

/// <summary>Línea enviada al guardar ambiente (solo tipos seleccionados con cantidad).</summary>
public class AmbienteEquipamientoLineaRequestDto
{
    [Required]
    public Guid TipoEquipoId { get; set; }

    [Range(1, 10000, ErrorMessage = "La cantidad debe estar entre 1 y 10000.")]
    public int Cantidad { get; set; }
}
