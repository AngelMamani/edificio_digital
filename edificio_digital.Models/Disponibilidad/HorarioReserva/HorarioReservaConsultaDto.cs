namespace edificio_digital.Models.Disponibilidad.HorarioReserva;

public class HorarioReservaConsultaDto
{
    public Guid AmbienteId { get; set; }
    public DateOnly Fecha { get; set; }
    public int DiaSemana { get; set; }
    public string DiaSemanaNombre { get; set; } = string.Empty;
    public IReadOnlyList<HorarioReservaVentanaDto> Ventanas { get; set; } = [];
    public bool TieneHorario => Ventanas.Count > 0;
}
