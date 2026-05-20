namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Estados operativos del equipo según el DER (recursos.equipos.estado).
public static class EquipoEstados
{
    public const string Operativo = "OPERATIVO";
    public const string Mantenimiento = "MANTENIMIENTO";
    public const string Baja = "BAJA";

    // Valida si el valor coincide con un estado conocido.
    public static bool EsValido(string estado) =>
        estado is Operativo or Mantenimiento or Baja;
}
