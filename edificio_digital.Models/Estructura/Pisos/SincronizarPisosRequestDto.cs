using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Estructura.Pisos;

/// <summary>Genera pisos 1..TotalPisos en el edificio (los que falten).</summary>
public class SincronizarPisosRequestDto
{
    [Display(Name = "Edificio")]
    [Required(ErrorMessage = "El edificio es obligatorio.")]
    public Guid EdificioId { get; set; }

    [Display(Name = "Total de pisos")]
    [Range(1, 100, ErrorMessage = "Indique entre 1 y 100 pisos.")]
    public int TotalPisos { get; set; } = 1;
}
