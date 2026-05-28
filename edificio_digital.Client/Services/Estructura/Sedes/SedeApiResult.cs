namespace edificio_digital.Client.Services.Estructura.Sedes;

public sealed class SedeApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? SedeId { get; init; }

    public static SedeApiResult Ok(Guid? sedeId = null, string message = "") =>
        new() { IsSuccess = true, SedeId = sedeId, Message = message };

    public static SedeApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
