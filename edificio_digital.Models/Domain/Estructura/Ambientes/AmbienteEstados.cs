namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public static class AmbienteEstados
{
    public const string Activo = "ACTIVO";
    public const string Bloqueado = "BLOQUEADO";
    public const string Inactivo = "INACTIVO";

    public static bool EsValido(string estado) =>
        estado is Activo or Bloqueado or Inactivo;
}
