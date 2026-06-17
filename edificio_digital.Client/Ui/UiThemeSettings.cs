namespace edificio_digital.Client.Ui;

/// <summary>Preferencias visuales del panel (persistidas en PostgreSQL; caché local en navegador).</summary>
public sealed class UiThemeSettings
{
    public bool DarkMode { get; set; }

    public string ButtonPrimary { get; set; } = "#c62828";
    public string ButtonHover { get; set; } = "#8e1c1c";

    public string TableHeaderBg { get; set; } = "#1a2744";
    public string TableHeaderText { get; set; } = "#f8fafc";
    public string TableRowStripe { get; set; } = "#eef1f6";
    public string TableRowHover { get; set; } = "#ffebee";

    public string SurfaceBg { get; set; } = "#f4f6fa";

    public static UiThemeSettings CreateDefault() => new();

    public static UiThemeSettings CreateDarkPreset() => new()
    {
        DarkMode = true,
        ButtonPrimary = "#ef5350",
        ButtonHover = "#c62828",
        TableHeaderBg = "#0f172a",
        TableHeaderText = "#f1f5f9",
        TableRowStripe = "#243044",
        TableRowHover = "#334155",
        SurfaceBg = "#0f172a"
    };

    public UiThemeSettings Clone() => new()
    {
        DarkMode = DarkMode,
        ButtonPrimary = ButtonPrimary,
        ButtonHover = ButtonHover,
        TableHeaderBg = TableHeaderBg,
        TableHeaderText = TableHeaderText,
        TableRowStripe = TableRowStripe,
        TableRowHover = TableRowHover,
        SurfaceBg = SurfaceBg
    };
}
