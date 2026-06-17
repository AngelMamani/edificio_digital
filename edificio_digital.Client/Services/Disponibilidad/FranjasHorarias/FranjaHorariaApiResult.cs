namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public sealed class FranjaHorariaApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? FranjaHorariaId { get; init; }

    public static FranjaHorariaApiResult Ok(Guid? id = null, string message = "") =>
        new() { IsSuccess = true, FranjaHorariaId = id, Message = message };

    public static FranjaHorariaApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
