using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Auth;

/// <summary>
/// Qué ve cada perfil en el panel admin.
/// Super admin: todo. Admin de dependencia: operación de su dependencia.
/// </summary>
public static class AdminPanelAccess
{
    public static bool PuedeGestionarEstructuraInstitucional(bool esSuperAdmin) => esSuperAdmin;

    public static bool PuedeGestionarUsuarios(bool esSuperAdmin) => esSuperAdmin;

    public static bool PuedeGestionarCatalogosGlobales(bool esSuperAdmin) => esSuperAdmin;

    public static bool PuedeGestionarAmbientes(bool esSuperAdmin, bool esAdminDependencia) =>
        esSuperAdmin || esAdminDependencia;

    public static bool PuedeGestionarReservas(bool esSuperAdmin, bool esAdminDependencia) =>
        esSuperAdmin || esAdminDependencia;

    public static bool PuedeVerAuditoria(bool esSuperAdmin, bool esAdminDependencia) =>
        esSuperAdmin || esAdminDependencia;

    public static string EtiquetaPanel(bool esSuperAdmin, bool esAdminDependencia) =>
        esSuperAdmin
            ? "Panel super administrador"
            : esAdminDependencia
                ? "Panel de dependencia"
                : "Panel administrador";
}
