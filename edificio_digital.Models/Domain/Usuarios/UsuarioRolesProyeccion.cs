namespace edificio_digital.Models.Domain.Usuarios;

// Roles de proyección en la entidad Usuario (lista en memoria; roles formales en seguridad.usuarios_roles).
public static class UsuarioRolesProyeccion
{
    public const string Admin = "admin";
    public const string Solicitante = "solicitante";

    public static bool EsValido(string codigo) =>
        codigo.Equals(Admin, StringComparison.OrdinalIgnoreCase) ||
        codigo.Equals(Solicitante, StringComparison.OrdinalIgnoreCase);

    public static List<string> NormalizarCodigos(IEnumerable<string> roles) =>
        roles
            .Select(r => r.Trim().ToLowerInvariant())
            .Where(r => !string.IsNullOrEmpty(r))
            .Distinct()
            .ToList();

    public static string? ObtenerCodigoInvalido(IReadOnlyList<string> roles) =>
        roles.FirstOrDefault(r => !EsValido(r));
}
