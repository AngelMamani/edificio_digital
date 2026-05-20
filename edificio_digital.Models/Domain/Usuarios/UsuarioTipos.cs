namespace edificio_digital.Models.Domain.Usuarios;

public static class UsuarioTipos
{
    public const string Usuario = "Usuario";
    public const string Administrador = "Administrador";

    public static bool EsValido(string tipo) =>
        tipo.Equals(Usuario, StringComparison.OrdinalIgnoreCase) ||
        tipo.Equals(Administrador, StringComparison.OrdinalIgnoreCase);
}
