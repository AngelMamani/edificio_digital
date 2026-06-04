namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

public static class TipoEquipoCatalogoSeed
{
    public const string Proyector = "PROYECTOR";
    public const string Computadora = "COMPUTADORA";
    public const string Silla = "SILLA";
    public const string Mesa = "MESA";
    public const string AireAcondicionado = "AIRE_ACONDICIONADO";
    public const string Pizarra = "PIZARRA";

    public static readonly IReadOnlyList<(string Codigo, string Nombre)> Items =
    [
        (Proyector, "Proyector"),
        (Computadora, "Computadora"),
        (Silla, "Silla"),
        (Mesa, "Mesa"),
        (AireAcondicionado, "Aire acondicionado"),
        (Pizarra, "Pizarra")
    ];
}
