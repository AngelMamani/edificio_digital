namespace edificio_digital.Models.Domain.Estructura.Dependencias;

public sealed class DependenciaConReferenciasException(string? message = null, Exception? innerException = null)
    : InvalidOperationException(
        message ?? "No se puede eliminar la dependencia porque tiene referencias relacionadas.",
        innerException);
