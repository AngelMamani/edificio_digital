namespace edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;

// Puerto de escritura: iniciar uso y cerrar sesión abierta.
public interface IHistorialUsoEquipoCommandRepository
{
    Task AddAsync(HistorialUsoEquipo registro, CancellationToken cancellationToken = default);

    Task CerrarUsoAsync(
        Guid registroId,
        DateTime fin,
        string? motivo,
        CancellationToken cancellationToken = default);
}
