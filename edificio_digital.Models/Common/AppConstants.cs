using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Domain.Usuarios;

namespace edificio_digital.Models.Common;

// Contratos compartidos (API REST, roles, policies, claims JWT).
// No incluir rutas Blazor ni layouts: viven en edificio_digital.Client (Presentation).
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
            public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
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

            public static class Catalogo
            {
                public const string Group = ApiBase + "/admin/auditoria/catalogo";
                public const string List = Group;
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
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class Edificios
            {
                public const string Group = ApiBase + "/admin/estructura/edificios";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class Pisos
            {
                public const string Group = ApiBase + "/admin/estructura/pisos";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public const string Sincronizar = Group + "/sincronizar";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class Dependencias
            {
                public const string Group = ApiBase + "/admin/estructura/dependencias";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class TiposAmbiente
            {
                public const string Group = ApiBase + "/admin/estructura/tipos-ambiente";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class TiposEquipo
            {
                public const string Group = ApiBase + "/admin/estructura/tipos-equipo";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
            }

            public static class Ambientes
            {
                public const string Group = ApiBase + "/admin/estructura/ambientes";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Permanente(Guid id) => $"{Group}/{id}/permanente";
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

            public static class HorarioReserva
            {
                public const string Consulta = ApiBase + "/admin/disponibilidad/horario-reserva";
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

            public static class Configuracion
            {
                public const string Apariencia = ApiBase + "/publico/configuracion/apariencia";
            }
        }

        public static class Configuracion
        {
            public static class Apariencia
            {
                public const string Group = ApiBase + "/admin/configuracion/apariencia";
            }
        }

        public static class Solicitante
        {
            public static class Reservas
            {
                public const string Group = ApiBase + "/solicitante/reservas";
                public const string List = Group;
                public const string ById = Group + "/{id:guid}";
                public static string Cancelar(Guid id) => $"{Group}/{id}/cancelar";
            }

            public static class Ambientes
            {
                public const string Group = ApiBase + "/solicitante/ambientes";
                public const string List = Group;
                public static string HorarioReserva(Guid ambienteId) =>
                    $"{Group}/{ambienteId}/horario-reserva";
            }
        }
    }

    // Rutas Blazor y layouts: ver edificio_digital.Client/Common/ClientAppConstants.cs (Presentation).

    public static class Auth
    {
        public const string CookieScheme = "EdificioDigitalAuth";
        public const string CookieName = "edificio_digital.auth";
    }

    // Alias hacia Domain: códigos en UsuarioRolesProyeccion, nombres en RolNombresSistema.
    public static class Roles
    {
        public const string SuperAdmin = UsuarioRolesProyeccion.SuperAdmin;
        public const string Admin = UsuarioRolesProyeccion.Admin;
        public const string Solicitante = UsuarioRolesProyeccion.Solicitante;

        public static readonly string[] PanelAdmin =
        [
            SuperAdmin,
            Admin
        ];

        public static class Display
        {
            public const string SuperAdmin = RolNombresSistema.SuperAdmin;
            public const string Admin = RolNombresSistema.Admin;
            public const string Solicitante = RolNombresSistema.Solicitante;
        }
    }

    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string SuperAdminOnly = "SuperAdminOnly";
        public const string SolicitanteOnly = "SolicitanteOnly";
    }

    public static class Claims
    {
        public const string UserId = "uid";
        public const string Email = "email";
        public const string NombreCompleto = "nombre_completo";
        public const string DependenciaId = "dependencia_id";
    }
}
