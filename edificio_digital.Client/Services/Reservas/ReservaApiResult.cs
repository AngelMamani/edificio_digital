namespace edificio_digital.Client.Services.Reservas;

public sealed class ReservaApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? ReservaId { get; init; }

    public static ReservaApiResult Ok(string message, Guid? reservaId = null) => new()
    {
        IsSuccess = true,
        Message = message,
        ReservaId = reservaId
    };

    public static ReservaApiResult Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
