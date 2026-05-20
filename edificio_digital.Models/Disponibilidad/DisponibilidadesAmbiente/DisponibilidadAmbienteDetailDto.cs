namespace edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

public class DisponibilidadAmbienteDetailDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid FranjaHorariaId { get; set; }
    public DateOnly VigenciaDesde { get; set; }
    public DateOnly? VigenciaHasta { get; set; }
    public bool Disponible { get; set; }
}
