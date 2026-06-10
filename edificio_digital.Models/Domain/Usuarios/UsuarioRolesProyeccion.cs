namespace edificio_digital.Models.Domain.Usuarios;

// Roles de proyección en la entidad Usuario (lista en memoria; roles formales en seguridad.usuarios_roles).
public static class UsuarioRolesProyeccion
{
    public const string SuperAdmin = "super_admin";
    public const string Admin = "admin";
    public const string Solicitante = "solicitante";

    public static bool EsValido(string codigo) =>
        codigo.Equals(SuperAdmin, StringComparison.OrdinalIgnoreCase)
        || codigo.Equals(Admin, StringComparison.OrdinalIgnoreCase)
        || codigo.Equals(Solicitante, StringComparison.OrdinalIgnoreCase);

    public static bool EsPerfilPanelAdmin(string codigo) =>
        codigo.Equals(SuperAdmin, StringComparison.OrdinalIgnoreCase)
        || codigo.Equals(Admin, StringComparison.OrdinalIgnoreCase);

    public static List<string> NormalizarCodigos(IEnumerable<string> roles) =>
        roles
            .Select(r => r.Trim().ToLowerInvariant())
            .Where(r => !string.IsNullOrEmpty(r))
            .Distinct()
            .ToList();

    public static string? ObtenerCodigoInvalido(IReadOnlyList<string> roles) =>
        roles.FirstOrDefault(r => !EsValido(r));

    public static string? ValidarPerfilUnico(IReadOnlyList<string> roles)
    {
        if (roles.Count == 0)
            return "Debe asignar un perfil de acceso.";

        if (roles.Count > 1)
            return "Solo puede asignarse un perfil: Super Administrador, Administrador o Solicitante.";

        var invalido = ObtenerCodigoInvalido(roles);
        return invalido is not null ? $"El rol '{invalido}' no es válido." : null;
    }

    public static string? ValidarDependenciaPorPerfil(IReadOnlyList<string> roles, Guid? dependenciaId)
    {
        if (roles.Count != 1)
            return null;

        var perfil = roles[0];
        if (perfil.Equals(Admin, StringComparison.OrdinalIgnoreCase)
            && (!dependenciaId.HasValue || dependenciaId == Guid.Empty))
            return "El administrador de dependencia debe tener una dependencia asignada.";

        return null;
    }
}
