namespace edificio_digital.Models.Domain.Usuarios;

public static class UsuarioTipos
{
    public const string Usuario = "Usuario";
    public const string Administrador = "Administrador";

    public static bool EsValido(string tipo) =>
        tipo.Equals(Usuario, StringComparison.OrdinalIgnoreCase) ||
        tipo.Equals(Administrador, StringComparison.OrdinalIgnoreCase);

    // Campo legacy en BD; se deriva siempre de los roles asignados (no se pide en UI).
    public static string DesdeRoles(IReadOnlyList<string> roles) =>
        roles.Any(r => r.Equals(UsuarioRolesProyeccion.SuperAdmin, StringComparison.OrdinalIgnoreCase)
            || r.Equals(UsuarioRolesProyeccion.Admin, StringComparison.OrdinalIgnoreCase))
            ? Administrador
            : Usuario;
}
