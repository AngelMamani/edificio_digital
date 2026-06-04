namespace edificio_digital.Models.Common;

/// <summary>Textos legibles en UI (código queda en BD; en pantalla prioriza nombre).</summary>
public static class EstructuraDisplayLabels
{
    public static string Sede(string codigo, string nombre) => NombreLegible(codigo, nombre);

    public static string Edificio(string codigo, string nombre) => NombreLegible(codigo, nombre);

    public static string Dependencia(string codigo, string nombre) => NombreLegible(codigo, nombre);

    public static string Ambiente(string codigo, string nombre) => NombreLegible(codigo, nombre);

    public static string TipoCatalogo(string codigo, string nombre) => NombreLegible(codigo, nombre);

    private static string NombreLegible(string codigo, string nombre) =>
        string.IsNullOrWhiteSpace(nombre) ? codigo.Trim() : nombre.Trim();
}
