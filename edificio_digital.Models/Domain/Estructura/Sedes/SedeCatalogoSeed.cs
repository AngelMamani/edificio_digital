namespace edificio_digital.Models.Domain.Estructura.Sedes;

// Sede de demostración del seeder; no se puede borrar físicamente del catálogo.
public static class SedeCatalogoSeed
{
    public const string CodigoPrincipal = "SEDE-PRINCIPAL";

    public static bool EsCodigoProtegido(string codigo) =>
        codigo.Trim().Equals(CodigoPrincipal, StringComparison.OrdinalIgnoreCase);
}
