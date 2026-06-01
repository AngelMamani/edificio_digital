namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public sealed class AmbienteConReferenciasException(string? message = null, Exception? innerException = null)
    : InvalidOperationException(
        message ?? "No se puede eliminar el ambiente porque tiene referencias relacionadas.",
        innerException);
