namespace edificio_digital.Models.Domain.Usuarios;

public sealed class UsuarioConReferenciasException : Exception
{
    public UsuarioConReferenciasException(string? message = null, Exception? innerException = null)
        : base(message ?? "No se puede eliminar el usuario porque tiene registros asociados en el sistema.", innerException)
    {
    }
}
