namespace edificio_digital.Client.Services.Estructura.Pisos;

public sealed class PisoApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? PisoId { get; init; }

    public static PisoApiResult Ok(Guid? pisoId = null, string message = "") =>
        new() { IsSuccess = true, PisoId = pisoId, Message = message };

    public static PisoApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
