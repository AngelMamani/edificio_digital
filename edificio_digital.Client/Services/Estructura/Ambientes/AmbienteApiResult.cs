namespace edificio_digital.Client.Services.Estructura.Ambientes;

public sealed class AmbienteApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? AmbienteId { get; init; }

    public static AmbienteApiResult Ok(Guid? ambienteId = null, string message = "") =>
        new() { IsSuccess = true, AmbienteId = ambienteId, Message = message };

    public static AmbienteApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
