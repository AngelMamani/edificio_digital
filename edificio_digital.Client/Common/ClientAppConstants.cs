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
            public const string Campus = "/admin/campus";
            public const string Sedes = "/admin/sedes";
            public const string SedesNuevo = "/admin/sedes/nuevo";
            public static string SedesEditar(Guid id) => $"/admin/sedes/{id}";
            public const string Edificios = "/admin/edificios";
            public const string EdificiosNuevo = "/admin/edificios/nuevo";
            public static string EdificiosEditar(Guid id) => $"/admin/edificios/{id}";
            public static string EdificiosNuevoParaSede(Guid sedeId) =>
                $"/admin/edificios/nuevo?sedeId={sedeId}";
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
            public static string AmbientesHorario(Guid id) => $"/admin/ambientes/{id}/horario";
            public const string Reservas = "/admin/reservas";
            public const string Configuracion = "/admin/configuracion";
            public const string ConfiguracionApariencia = "/admin/configuracion/apariencia";
            public const string ConfiguracionFranjasHorarias = "/admin/configuracion/franjas-horarias";
            public const string ConfiguracionFranjasHorariasNuevo = "/admin/configuracion/franjas-horarias/nuevo";
            public static string ConfiguracionFranjasHorariasEditar(Guid id) =>
                $"/admin/configuracion/franjas-horarias/{id}";
            public const string ConfiguracionPrioridadesReserva = "/admin/configuracion/prioridades-reserva";
        }

        public static class Auth
        {
            public const string Login = "/login";
            public const string AccessDenied = "/access-denied";
        }

        /// <summary>Portal público: reservas autenticadas (rol solicitante). API sin cambios.</summary>
        public static class Reservas
        {
            public const string MiCuenta = "/mi-cuenta";
            public const string Reservar = "/reservar";
            public const string MisReservas = "/mis-reservas";
            public const string Disponibilidad = "/disponibilidad";
            public const string Ambientes = "/ambientes";
            public const string MiPerfil = "/solicitante/mi-perfil";

            public static string DisponibilidadPara(Guid ambienteId) =>
                $"{Disponibilidad}?ambiente={ambienteId}";

            public static string ReservarPara(Guid ambienteId) =>
                $"{Reservar}?ambiente={ambienteId}";
        }

        public const string Home = "/";
        public const string Login = Auth.Login;
        public const string AccessDenied = Auth.AccessDenied;
        public const string AdminHome = Admin.Home;
        public const string AdminUsuarios = Admin.UsuariosList;
        public const string AdminCampus = Admin.Campus;
        public const string AdminSedes = Admin.Campus;
        public const string AdminEdificios = Admin.Campus;
        public const string AdminPisos = Admin.Campus;
        public const string AdminDependencias = Admin.Dependencias;
        public const string AdminTiposAmbiente = Admin.TiposAmbiente;
        public const string AdminTiposEquipo = Admin.TiposEquipo;
        public const string AdminAmbientes = Admin.Ambientes;
        public const string AdminReservas = Admin.Reservas;
        public const string AdminAuditoria = Admin.Auditoria;
        public const string AdminConfiguracion = Admin.Configuracion;

        public const string Reservar = Reservas.Reservar;
        public const string MiCuenta = Reservas.MiCuenta;
        public const string MisReservas = Reservas.MisReservas;
        public const string ConsultarDisponibilidad = Reservas.Disponibilidad;
        public const string AmbientesReservables = Reservas.Ambientes;
        public const string MiPerfil = Reservas.MiPerfil;
    }
}
