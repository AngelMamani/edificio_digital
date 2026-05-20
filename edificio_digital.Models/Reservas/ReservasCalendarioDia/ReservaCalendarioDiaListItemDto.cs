namespace edificio_digital.Models.Reservas.ReservasCalendarioDia;

public class ReservaCalendarioDiaListItemDto
{
    public Guid Id { get; set; }
    public Guid ReservaId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public string Estado { get; set; } = string.Empty;
}
