using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Client.Services.Auditoria;

public static class AuditoriaAccionLabels
{
    public static string FormatearAccion(string accion) => accion.ToUpperInvariant() switch
    {
        AuditoriaAcciones.Insertar => "Alta",
        AuditoriaAcciones.Actualizar => "Cambio",
        AuditoriaAcciones.Eliminar => "Eliminación",
        AuditoriaAcciones.Consultar => "Consulta",
        _ => accion
    };

    public static string FormatearTabla(string tabla) => tabla.ToLowerInvariant() switch
    {
        AuditoriaTablas.Reservas => "Reservas",
        AuditoriaTablas.Ambientes => "Ambientes",
        AuditoriaTablas.Usuarios => "Usuarios",
        _ => tabla
    };

    public static string FormatearFechaHora(DateTime fechaHora) =>
        fechaHora.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

    public static string BadgeCssAccion(string accion) => accion.ToUpperInvariant() switch
    {
        AuditoriaAcciones.Insertar => "success",
        AuditoriaAcciones.Actualizar => "primary",
        AuditoriaAcciones.Eliminar => "danger",
        _ => "secondary"
    };
}
