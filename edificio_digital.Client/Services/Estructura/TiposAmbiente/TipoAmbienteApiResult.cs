namespace edificio_digital.Client.Services.Estructura.TiposAmbiente;

public sealed class TipoAmbienteApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? TipoAmbienteId { get; init; }

    public static TipoAmbienteApiResult Ok(Guid? id = null, string message = "") =>
        new() { IsSuccess = true, TipoAmbienteId = id, Message = message };

    public static TipoAmbienteApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
