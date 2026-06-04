namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

/// <summary>Valores iniciales del catálogo (idempotente en <c>CatalogSeeder</c>).</summary>
public static class TipoAmbienteCatalogoSeed
{
    public const string Aula = "AULA";
    public const string Laboratorio = "LABORATORIO";
    public const string Auditorio = "AUDITORIO";

    public static readonly IReadOnlyList<(string Codigo, string Nombre)> Items =
    [
        (Aula, "Aula"),
        (Laboratorio, "Laboratorio"),
        (Auditorio, "Auditorio")
    ];
}
