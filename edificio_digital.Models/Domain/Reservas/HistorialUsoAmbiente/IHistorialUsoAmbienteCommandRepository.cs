namespace edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

public interface IHistorialUsoAmbienteCommandRepository
{
    Task AddAsync(HistorialUsoAmbiente registro, CancellationToken cancellationToken = default);

    Task CerrarUsoAsync(
        Guid registroId,
        DateTime fin,
        string? observacion,
        CancellationToken cancellationToken = default);
}
