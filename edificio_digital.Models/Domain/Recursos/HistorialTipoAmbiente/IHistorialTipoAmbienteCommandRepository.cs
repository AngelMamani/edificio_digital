namespace edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;

// Puerto de escritura: solo alta (trazabilidad append-only).
public interface IHistorialTipoAmbienteCommandRepository
{
    Task AddAsync(HistorialTipoAmbiente registro, CancellationToken cancellationToken = default);
}
