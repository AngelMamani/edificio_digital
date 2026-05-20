namespace edificio_digital.Models.Domain.Usuarios;

// Cuenta de arranque creada por DbSeeder; no usar en altas manuales.
public static class UsuarioSistemaSeed
{
    public const string Email = "admin@edificiodigital.com";
    public const string NombreUsuario = "admin";

    public static bool EsEmailReservado(string email) =>
        Usuario.NormalizarEmail(email) == Usuario.NormalizarEmail(Email);

    public static bool EsNombreUsuarioReservado(string nombreUsuario) =>
        nombreUsuario.Trim().Equals(NombreUsuario, StringComparison.OrdinalIgnoreCase);

    public static bool EsCuentaReservadaParaAlta(string email, string nombreUsuario) =>
        EsEmailReservado(email) || EsNombreUsuarioReservado(nombreUsuario);
}
