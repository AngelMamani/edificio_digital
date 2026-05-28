namespace edificio_digital.Client.Services.Estructura.Edificios;

public sealed class EdificioApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? EdificioId { get; init; }

    public static EdificioApiResult Ok(Guid? edificioId = null, string message = "") =>
        new() { IsSuccess = true, EdificioId = edificioId, Message = message };

    public static EdificioApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
