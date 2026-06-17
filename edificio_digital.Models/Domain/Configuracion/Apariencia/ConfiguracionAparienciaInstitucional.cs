namespace edificio_digital.Models.Domain.Configuracion.Apariencia;

/// <summary>Configuración visual institucional (fila única en sistema.configuracion_apariencia).</summary>
public class ConfiguracionAparienciaInstitucional
{
    public static readonly Guid IdInstitucional = Guid.Parse("f1a2b3c4-5d6e-4f70-a801-000000000001");

    public Guid Id { get; set; } = IdInstitucional;
    public bool DarkMode { get; set; }
    public string ButtonPrimary { get; set; } = "#c62828";
    public string ButtonHover { get; set; } = "#8e1c1c";
    public string TableHeaderBg { get; set; } = "#1a2744";
    public string TableHeaderText { get; set; } = "#f8fafc";
    public string TableRowStripe { get; set; } = "#eef1f6";
    public string TableRowHover { get; set; } = "#ffebee";
    public string SurfaceBg { get; set; } = "#f4f6fa";
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public static ConfiguracionAparienciaInstitucional CrearPorDefecto() => new()
    {
        Id = IdInstitucional,
        DarkMode = false,
        ButtonPrimary = "#c62828",
        ButtonHover = "#8e1c1c",
        TableHeaderBg = "#1a2744",
        TableHeaderText = "#f8fafc",
        TableRowStripe = "#eef1f6",
        TableRowHover = "#ffebee",
        SurfaceBg = "#f4f6fa"
    };

    public static ConfiguracionAparienciaInstitucional CrearOscuroPorDefecto() => new()
    {
        Id = IdInstitucional,
        DarkMode = true,
        ButtonPrimary = "#ef5350",
        ButtonHover = "#c62828",
        TableHeaderBg = "#0f172a",
        TableHeaderText = "#f1f5f9",
        TableRowStripe = "#243044",
        TableRowHover = "#334155",
        SurfaceBg = "#0f172a"
    };

    public void Validar()
    {
        ButtonPrimary = NormalizarHex(ButtonPrimary, "#c62828");
        ButtonHover = NormalizarHex(ButtonHover, "#8e1c1c");
        TableHeaderBg = NormalizarHex(TableHeaderBg, "#1a2744");
        TableHeaderText = NormalizarHex(TableHeaderText, "#f8fafc");
        TableRowStripe = NormalizarHex(TableRowStripe, "#eef1f6");
        TableRowHover = NormalizarHex(TableRowHover, "#ffebee");
        SurfaceBg = NormalizarHex(SurfaceBg, "#f4f6fa");
    }

    public static string NormalizarHex(string? valor, string fallback)
    {
        if (string.IsNullOrWhiteSpace(valor)) return fallback;
        var v = valor.Trim();
        if (!v.StartsWith('#')) v = "#" + v;
        return v.Length == 7 && v[1..].All(c => Uri.IsHexDigit(c)) ? v.ToLowerInvariant() : fallback;
    }
}
