namespace edificio_digital.Models.Domain.Estructura.Dependencias;

public static class DependenciaTipos
{
    public const string Facultad = "FACULTAD";
    public const string AreaAdministrativa = "AREA_ADMINISTRATIVA";

    public static bool EsValido(string tipo) =>
        tipo is Facultad or AreaAdministrativa;
}
