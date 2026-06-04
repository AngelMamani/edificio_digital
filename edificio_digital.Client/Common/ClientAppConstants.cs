namespace edificio_digital.Client.Common;

// Presentation (Client WASM): rutas de navegación Blazor.
// Contratos HTTP y auth compartidos: edificio_digital.Models.Common.AppConstants (Core).
public static class ClientAppConstants
{
    public static class BlazorRoutes
    {
        public static class Admin
        {
            public const string Home = "/admin";
            public const string UsuariosList = "/admin/usuarios-list";
            public const string UsuariosNuevo = "/admin/usuarios/nuevo";
            public static string UsuariosEditar(Guid id) => $"/admin/usuarios/{id}";
            public const string Auditoria = "/admin/auditoria";
            public const string Sedes = "/admin/sedes";
            public const string SedesNuevo = "/admin/sedes/nuevo";
            public static string SedesEditar(Guid id) => $"/admin/sedes/{id}";
            public const string Edificios = "/admin/edificios";
            public const string EdificiosNuevo = "/admin/edificios/nuevo";
            public static string EdificiosEditar(Guid id) => $"/admin/edificios/{id}";
            public const string Pisos = "/admin/pisos";
            public const string PisosNuevo = "/admin/pisos/nuevo";
            public static string PisosEditar(Guid id) => $"/admin/pisos/{id}";
            public const string Dependencias = "/admin/dependencias";
            public const string DependenciasNuevo = "/admin/dependencias/nuevo";
            public static string DependenciasEditar(Guid id) => $"/admin/dependencias/{id}";
            public const string TiposAmbiente = "/admin/tipos-ambiente";
            public const string TiposAmbienteNuevo = "/admin/tipos-ambiente/nuevo";
            public static string TiposAmbienteEditar(Guid id) => $"/admin/tipos-ambiente/{id}";
            public const string TiposEquipo = "/admin/tipos-equipo";
            public const string TiposEquipoNuevo = "/admin/tipos-equipo/nuevo";
            public static string TiposEquipoEditar(Guid id) => $"/admin/tipos-equipo/{id}";
            public const string Ambientes = "/admin/ambientes";
            public const string AmbientesNuevo = "/admin/ambientes/nuevo";
            public static string AmbientesEditar(Guid id) => $"/admin/ambientes/{id}";
            public const string Reservas = "/admin/reservas";
        }

        public static class Auth
        {
            public const string Login = "/login";
            public const string AccessDenied = "/access-denied";
        }

        public static class Solicitante
        {
            public const string Home = "/solicitante";
            public const string NuevaReserva = "/solicitante/nueva-reserva";
            public const string MisReservas = "/solicitante/mis-reservas";
            public const string Ambientes = "/solicitante/ambientes";
            public const string Disponibilidad = "/solicitante/disponibilidad";
        }

        public const string Home = "/";
        public const string Login = Auth.Login;
        public const string AccessDenied = Auth.AccessDenied;
        public const string AdminHome = Admin.Home;
        public const string AdminUsuarios = Admin.UsuariosList;
        public const string AdminSedes = Admin.Sedes;
        public const string AdminEdificios = Admin.Edificios;
        public const string AdminPisos = Admin.Pisos;
        public const string AdminDependencias = Admin.Dependencias;
        public const string AdminTiposAmbiente = Admin.TiposAmbiente;
        public const string AdminTiposEquipo = Admin.TiposEquipo;
        public const string AdminAmbientes = Admin.Ambientes;
        public const string AdminReservas = Admin.Reservas;
        public const string AdminAuditoria = Admin.Auditoria;
        public const string SolicitanteHome = Solicitante.Home;
        public const string SolicitanteNuevaReserva = Solicitante.NuevaReserva;
        public const string SolicitanteMisReservas = Solicitante.MisReservas;
        public const string SolicitanteAmbientes = Solicitante.Ambientes;
        public const string SolicitanteDisponibilidad = Solicitante.Disponibilidad;
    }
}
