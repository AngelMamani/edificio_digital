namespace edificio_digital.Models.Disponibilidad.FranjasHorarias;

public class FranjaHorariaDetailDto
{
    public Guid Id { get; set; }
    public int DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
}
