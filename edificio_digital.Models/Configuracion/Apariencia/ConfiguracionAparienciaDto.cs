namespace edificio_digital.Models.Configuracion.Apariencia;

public class ConfiguracionAparienciaDto
{
    public bool DarkMode { get; set; }
    public string ButtonPrimary { get; set; } = "#c62828";
    public string ButtonHover { get; set; } = "#8e1c1c";
    public string TableHeaderBg { get; set; } = "#1a2744";
    public string TableHeaderText { get; set; } = "#f8fafc";
    public string TableRowStripe { get; set; } = "#eef1f6";
    public string TableRowHover { get; set; } = "#ffebee";
    public string SurfaceBg { get; set; } = "#f4f6fa";
    public DateTime? ModificadoEn { get; set; }
}
