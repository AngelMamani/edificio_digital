namespace edificio_digital.Models.Disponibilidad.FranjasHorarias;

public class FranjaHorariaListItemDto
{
    public Guid Id { get; set; }
    public int DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public bool TieneDisponibilidades { get; set; }
}
