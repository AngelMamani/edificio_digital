using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Configuracion.Apariencia;

public class GuardarConfiguracionAparienciaRequestDto
{
    public bool DarkMode { get; set; }

    [Required, MaxLength(7)]
    public string ButtonPrimary { get; set; } = "#c62828";

    [Required, MaxLength(7)]
    public string ButtonHover { get; set; } = "#8e1c1c";

    [Required, MaxLength(7)]
    public string TableHeaderBg { get; set; } = "#1a2744";

    [Required, MaxLength(7)]
    public string TableHeaderText { get; set; } = "#f8fafc";

    [Required, MaxLength(7)]
    public string TableRowStripe { get; set; } = "#eef1f6";

    [Required, MaxLength(7)]
    public string TableRowHover { get; set; } = "#ffebee";

    [Required, MaxLength(7)]
    public string SurfaceBg { get; set; } = "#f4f6fa";
}
