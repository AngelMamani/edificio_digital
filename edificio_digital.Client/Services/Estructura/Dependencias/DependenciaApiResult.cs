namespace edificio_digital.Client.Services.Estructura.Dependencias;

public sealed class DependenciaApiResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public Guid? DependenciaId { get; init; }

    public static DependenciaApiResult Ok(Guid? dependenciaId = null, string message = "") =>
        new() { IsSuccess = true, DependenciaId = dependenciaId, Message = message };

    public static DependenciaApiResult Fail(string message) =>
        new() { IsSuccess = false, Message = message };
}
