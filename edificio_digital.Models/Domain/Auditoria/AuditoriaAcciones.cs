namespace edificio_digital.Models.Domain.Auditoria;

// Acciones comunes en registros de auditoría (RF15).
public static class AuditoriaAcciones
{
    public const string Insertar = "INSERTAR";
    public const string Actualizar = "ACTUALIZAR";
    public const string Eliminar = "ELIMINAR";
    public const string Consultar = "CONSULTAR";

    public static bool EsValida(string accion) =>
        accion is Insertar or Actualizar or Eliminar or Consultar;
}
