namespace edificio_digital.Client.Services.Usuarios;

public sealed class UsuarioApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? UsuarioId { get; init; }

    public static UsuarioApiResult Ok(Guid? usuarioId = null, string message = "") =>
        new() { IsSuccess = true, UsuarioId = usuarioId, Message = message };

    public static UsuarioApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
