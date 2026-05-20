namespace edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;

// Puerto de lectura: listado de disponibilidades con filtros.
public interface IDisponibilidadAmbienteRepository
{
    Task<IReadOnlyList<DisponibilidadAmbiente>> ListAsync(
        Guid? ambienteId = null,
        Guid? franjaHorariaId = null,
        bool soloDisponibles = false,
        DateOnly? vigenteEn = null,
        CancellationToken cancellationToken = default);
}
