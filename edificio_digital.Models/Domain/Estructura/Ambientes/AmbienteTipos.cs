namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public static class AmbienteTipos
{
    public const string Aula = "AULA";
    public const string Laboratorio = "LABORATORIO";
    public const string Oficina = "OFICINA";
    public const string Salon = "SALON";

    // Valida si el valor coincide con un tipo conocido del catálogo.
    public static bool EsValido(string tipo) =>
        tipo is Aula or Laboratorio or Oficina or Salon;
}
