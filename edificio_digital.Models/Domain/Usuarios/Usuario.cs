namespace edificio_digital.Models.Domain.Usuarios;

/// <summary>
/// Entidad de dominio para administración de usuarios (RF10).
/// No incluye contraseña: para autenticación usar <see cref="edificio_digital.Models.Domain.Auth.UserCredential"/>.
/// </summary>
public class Usuario
{
    public Guid Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Tipo { get; set; } = UsuarioTipos.Usuario;
    public bool Activo { get; set; } = true;
    public Guid? DependenciaId { get; set; }
    public List<string> Roles { get; set; } = [];

    public static string NormalizarEmail(string email) =>
        email.Trim().ToLowerInvariant();

    public static string NormalizarNombreUsuario(string nombreUsuario) =>
        nombreUsuario.Trim();

    public static string NormalizarNombreCompleto(string nombreCompleto) =>
        nombreCompleto.Trim();

    public static string NormalizarTipo(string tipo) =>
        tipo.Trim();

    public bool TieneRolesAsignados => Roles.Count > 0;

    /// <summary>
    /// Reglas estables del dominio antes de persistir (Application puede llamar esto).
    /// </summary>
    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(NombreUsuario))
            return "El nombre de usuario es obligatorio.";

        if (NombreUsuario.Length > 50)
            return "El nombre de usuario no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Email))
            return "El correo electrónico es obligatorio.";

        if (Email.Length > 200)
            return "El correo no puede superar 200 caracteres.";

        if (string.IsNullOrWhiteSpace(NombreCompleto))
            return "El nombre completo es obligatorio.";

        if (NombreCompleto.Length > 250)
            return "El nombre completo no puede superar 250 caracteres.";

        if (string.IsNullOrWhiteSpace(Tipo))
            return "El tipo de usuario es obligatorio.";

        if (!UsuarioTipos.EsValido(Tipo))
            return $"El tipo '{Tipo}' no es válido.";

        if (!TieneRolesAsignados)
            return "Debe asignar al menos un rol.";

        var rolInvalido = UsuarioRolesProyeccion.ObtenerCodigoInvalido(Roles);
        if (rolInvalido is not null)
            return $"El rol '{rolInvalido}' no es válido.";

        return null;
    }
}
