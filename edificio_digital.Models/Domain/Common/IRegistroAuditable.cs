namespace edificio_digital.Models.Domain.Common;

// Trazabilidad estándar en catálogos institucionales (RNF03).
public interface IRegistroAuditable
{
    DateTime? CreadoEn { get; set; }
    Guid? CreadoPorUsuarioId { get; set; }
    DateTime? ModificadoEn { get; set; }
    Guid? ModificadoPorUsuarioId { get; set; }
}
