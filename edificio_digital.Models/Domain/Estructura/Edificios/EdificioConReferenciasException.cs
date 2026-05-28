namespace edificio_digital.Models.Domain.Estructura.Edificios;

public sealed class EdificioConReferenciasException(string? message = null, Exception? innerException = null)
    : InvalidOperationException(
        message ?? "No se puede eliminar el edificio porque tiene referencias relacionadas.",
        innerException);
