namespace edificio_digital.Client.Services.Estructura.TiposEquipo;

public sealed class TipoEquipoApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? TipoEquipoId { get; init; }

    public static TipoEquipoApiResult Ok(Guid? id = null, string message = "") =>
        new() { IsSuccess = true, TipoEquipoId = id, Message = message };

    public static TipoEquipoApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
