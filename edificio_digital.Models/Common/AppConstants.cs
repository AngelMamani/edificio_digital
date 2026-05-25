using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Domain.Usuarios;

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

        public static class Usuarios
        {
            public const string Group = ApiBase + "/admin/usuarios";
            public const string List = Group;
            public const string ById = Group + "/{id:guid}";
            public const string Roles = Group + "/{id:guid}/roles";
        }

        public static class Auditoria
        {
            public static class Bitacora
            {
                public const string Group = ApiBase + "/admin/auditoria/bitacora";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class HistorialLogin
            {
                public const string Group = ApiBase + "/admin/auditoria/historial-login";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class HistorialConfiguracion
            {
                public const string Group = ApiBase + "/admin/auditoria/historial-configuracion";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class HistorialMovimientoGlobal
            {
                public const string Group = ApiBase + "/admin/auditoria/historial-movimiento-global";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }
        }

        public static class Seguridad
        {
            public static class Roles
            {
                public const string Group = ApiBase + "/admin/seguridad/roles";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string Permisos = ById + "/permisos";
            }

            public static class Permisos
            {
                public const string Group = ApiBase + "/admin/seguridad/permisos";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class RolesPermisos
            {
                public const string Group = ApiBase + "/admin/seguridad/roles-permisos";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class UsuariosRoles
            {
                public const string Group = ApiBase + "/admin/seguridad/usuarios-roles";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string Finalizar = ById + "/finalizar";
            }
        }

        public static class Estructura
        {
            public static class Sedes
            {
                public const string Group = ApiBase + "/admin/estructura/sedes";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class Edificios
            {
                public const string Group = ApiBase + "/admin/estructura/edificios";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class Pisos
            {
                public const string Group = ApiBase + "/admin/estructura/pisos";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class Dependencias
            {
                public const string Group = ApiBase + "/admin/estructura/dependencias";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class Ambientes
            {
                public const string Group = ApiBase + "/admin/estructura/ambientes";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }
        }

        public static class Reservas
        {
            public static class PrioridadesReserva
            {
                public const string Group = ApiBase + "/admin/reservas/prioridades";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class Gestion
            {
                public const string Group = ApiBase + "/admin/reservas";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string Estado = ById + "/estado";
            }

            public static class CalendarioDias
            {
                public const string Group = ApiBase + "/admin/reservas/calendario-dias";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class HistorialUsoAmbiente
            {
                public const string Group = ApiBase + "/admin/reservas/historial-uso-ambiente";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string CerrarUso = ById + "/cerrar";
            }
        }

        public static class Disponibilidad
        {
            public static class FranjasHorarias
            {
                public const string Group = ApiBase + "/admin/disponibilidad/franjas-horarias";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class DisponibilidadesAmbiente
            {
                public const string Group = ApiBase + "/admin/disponibilidad/disponibilidades-ambiente";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }
        }

        public static class Recursos
        {
            public static class Equipos
            {
                public const string Group = ApiBase + "/admin/recursos/equipos";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class HistorialTipoAmbiente
            {
                public const string Group = ApiBase + "/admin/recursos/historial-tipo-ambiente";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
            }

            public static class BloqueosAmbiente
            {
                public const string Group = ApiBase + "/admin/recursos/bloqueos-ambiente";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string Desbloquear = ById + "/desbloquear";
            }

            public static class HistorialUsoEquipo
            {
                public const string Group = ApiBase + "/admin/recursos/historial-uso-equipo";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string CerrarUso = ById + "/cerrar";
            }
        }

        public static class Publico
        {
            public static class Ambientes
            {
                public const string Disponibilidad = ApiBase + "/publico/ambientes/disponibilidad";
            }
        }
    }

    public static class BlazorRoutes
    {
        public static class Admin
        {
            public const string Home = "/admin";
            public const string UsuariosList = "/admin/usuarios-list";
            public const string UsuariosNuevo = "/admin/usuarios/nuevo";
            public static string UsuariosEditar(Guid id) => $"/admin/usuarios/{id}";
            public const string BitacoraAuditoria = "/admin/auditoria/bitacora";
            public const string HistorialLogin = "/admin/auditoria/historial-login";
            public const string HistorialConfiguracion = "/admin/auditoria/historial-configuracion";
            public const string HistorialMovimientoGlobal = "/admin/auditoria/historial-movimiento-global";
            public const string RolesCatalogo = "/admin/seguridad/roles";
            public const string Permisos = "/admin/seguridad/permisos";
            public const string RolesPermisos = "/admin/seguridad/roles-permisos";
            public const string UsuariosRoles = "/admin/seguridad/usuarios-roles";
            public const string Auditoria = "/admin/auditoria";
            public const string Sedes = "/admin/sedes";
            public const string Edificios = "/admin/edificios";
            public const string Pisos = "/admin/pisos";
            public const string Dependencias = "/admin/dependencias";
            public const string Ambientes = "/admin/ambientes";
            public const string PrioridadesReserva = "/admin/reservas/prioridades";
            public const string Reservas = "/admin/reservas";
            public const string ReservasCalendarioDias = "/admin/reservas/calendario-dias";
            public const string HistorialUsoAmbiente = "/admin/reservas/historial-uso-ambiente";
            public const string FranjasHorarias = "/admin/disponibilidad/franjas-horarias";
            public const string DisponibilidadesAmbiente = "/admin/disponibilidad/disponibilidades-ambiente";
            public const string Equipos = "/admin/recursos/equipos";
            public const string HistorialTipoAmbiente = "/admin/recursos/historial-tipo-ambiente";
            public const string BloqueosAmbiente = "/admin/recursos/bloqueos-ambiente";
            public const string HistorialUsoEquipo = "/admin/recursos/historial-uso-equipo";
        }

        public static class Publico
        {
            public const string AmbientesDisponibles = "/publico/ambientes";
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

        // Alias planos para layouts/dashboard (misma ruta que Admin.*).
        public const string Home = "/";
        public const string Login = Auth.Login;
        public const string AccessDenied = Auth.AccessDenied;
        public const string AdminHome = Admin.Home;
        public const string AdminUsuarios = Admin.UsuariosList;
        public const string AdminSedes = Admin.Sedes;
        public const string AdminEdificios = Admin.Edificios;
        public const string AdminPisos = Admin.Pisos;
        public const string AdminDependencias = Admin.Dependencias;
        public const string AdminAmbientes = Admin.Ambientes;
        public const string AdminReservas = Admin.Reservas;
        public const string AdminAuditoria = Admin.Auditoria;
        public const string SolicitanteHome = Solicitante.Home;
        public const string SolicitanteNuevaReserva = Solicitante.NuevaReserva;
        public const string SolicitanteMisReservas = Solicitante.MisReservas;
        public const string SolicitanteAmbientes = Solicitante.Ambientes;
        public const string SolicitanteDisponibilidad = Solicitante.Disponibilidad;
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

    // Alias hacia Domain: códigos en UsuarioRolesProyeccion, nombres en RolNombresSistema.
    public static class Roles
    {
        public const string Admin = UsuarioRolesProyeccion.Admin;
        public const string Solicitante = UsuarioRolesProyeccion.Solicitante;

        public static class Display
        {
            public const string Admin = RolNombresSistema.Admin;
            public const string Solicitante = RolNombresSistema.Solicitante;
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
