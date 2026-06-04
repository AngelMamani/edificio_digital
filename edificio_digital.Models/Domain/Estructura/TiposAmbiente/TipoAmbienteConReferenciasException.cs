namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

public sealed class TipoAmbienteConReferenciasException(Exception? innerException = null)
    : Exception("El tipo de ambiente tiene referencias asociadas.", innerException);
