namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Puerto de consultas puntuales y unicidad (índice día + inicio + fin).
public interface IFranjaHorariaQueryRepository
{
    Task<FranjaHoraria?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDiaYHorarioAsync(
        int diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFin,
        Guid? excludeFranjaId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneDisponibilidadesVinculadasAsync(Guid franjaHorariaId, CancellationToken cancellationToken = default);
}
