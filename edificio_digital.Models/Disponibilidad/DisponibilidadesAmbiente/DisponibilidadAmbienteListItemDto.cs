namespace edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

public class DisponibilidadAmbienteListItemDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid FranjaHorariaId { get; set; }
    public DateOnly VigenciaDesde { get; set; }
    public DateOnly? VigenciaHasta { get; set; }
    public bool Disponible { get; set; }
    public int? DiaSemana { get; set; }
    public TimeOnly? HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
}
