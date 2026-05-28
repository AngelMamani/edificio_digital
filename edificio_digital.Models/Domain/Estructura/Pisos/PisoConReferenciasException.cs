namespace edificio_digital.Models.Domain.Estructura.Pisos;

public sealed class PisoConReferenciasException(string? message = null, Exception? innerException = null)
    : InvalidOperationException(
        message ?? "No se puede eliminar el piso porque tiene referencias relacionadas.",
        innerException);
