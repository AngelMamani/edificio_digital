namespace edificio_digital.Models.Common;

public static class AppConstants
{
    public static class ApiRoutes
    {
        public const string ApiBase = "/api";

        public static class Auth
        {
            public const string Group = ApiBase + "/auth";
            public const string Login = Group + "/login";
            public const string Refresh = Group + "/refresh";
            public const string Logout = Group + "/logout";
        }
    }

    /// <summary>Rutas Blazor WASM (lowercase). Fuente de verdad para navegación en el cliente.</summary>
    public static class BlazorRoutes
    {
        public const string Home = "/";
        public const string Login = "/login";
        public const string AccessDenied = "/access-denied";
        public const string AdminHome = "/admin";
        public const string AdminUsuarios = "/admin/usuarios-list";
        public const string AdminSedes = "/admin/sedes";
        public const string AdminEdificios = "/admin/edificios";
        public const string AdminPisos = "/admin/pisos";
        public const string AdminDependencias = "/admin/dependencias";
        public const string AdminAmbientes = "/admin/ambientes";
        public const string AdminReservas = "/admin/reservas";
        public const string AdminAuditoria = "/admin/auditoria";
        public const string SolicitanteHome = "/solicitante";
        public const string SolicitanteNuevaReserva = "/solicitante/nueva-reserva";
        public const string SolicitanteMisReservas = "/solicitante/mis-reservas";
        public const string SolicitanteAmbientes = "/solicitante/ambientes";
        public const string SolicitanteDisponibilidad = "/solicitante/disponibilidad";
    }

    [Obsolete("Usar BlazorRoutes en el cliente WASM.")]
    public static class Pages
    {
        public const string Home = "/Index";
        public const string Login = "/Login";
        public const string AccessDenied = "/AccessDenied";
        public const string AdminHome = "/Admin/Index";
        public const string SolicitanteHome = "/Solicitante/Index";
    }

    public static class Layouts
    {
        public const string Public = "_LayoutPublic";
        public const string Admin = "_LayoutAdmin";
        public const string Solicitante = "_LayoutSolicitante";
        public const string Login = "_LayoutLogin";
    }

    public static class Auth
    {
        public const string CookieScheme = "EdificioDigitalAuth";
        public const string CookieName = "edificio_digital.auth";
    }

    public static class Roles
    {
        public const string Admin = "admin";
        public const string Solicitante = "solicitante";

        public static class Display
        {
            public const string Admin = "Administrador";
            public const string Solicitante = "Solicitante";
        }
    }

    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string SolicitanteOnly = "SolicitanteOnly";
    }

    public static class Claims
    {
        public const string UserId = "uid";
        public const string Email = "email";
        public const string NombreCompleto = "nombre_completo";
    }
}
