namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Catálogo de tipos de equipo permitidos en el dominio (RF03).
public static class EquipoTipos
{
    public const string Proyeccion = "PROYECCION";
    public const string Computadora = "COMPUTADORA";
    public const string Mobiliario = "MOBILIARIO";
    public const string Red = "RED";
    public const string Otro = "OTRO";

    // Valida si el valor coincide con un tipo conocido del catálogo.
    public static bool EsValido(string tipo) =>
        tipo is Proyeccion or Computadora or Mobiliario or Red or Otro;
}
