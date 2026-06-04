namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

public sealed class TipoEquipoConReferenciasException(Exception? innerException = null)
    : Exception("El tipo de equipo tiene referencias asociadas.", innerException);
