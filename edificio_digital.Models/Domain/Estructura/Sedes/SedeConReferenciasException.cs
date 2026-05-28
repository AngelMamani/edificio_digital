namespace edificio_digital.Models.Domain.Estructura.Sedes;

// Señala una violación de integridad al intentar borrar una sede con entidades hijas.
public sealed class SedeConReferenciasException(string? message = null, Exception? innerException = null)
    : InvalidOperationException(
        message ?? "No se puede eliminar la sede porque tiene referencias relacionadas.",
        innerException);
