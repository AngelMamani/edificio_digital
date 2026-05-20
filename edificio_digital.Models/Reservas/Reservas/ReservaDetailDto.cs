namespace edificio_digital.Models.Reservas.Reservas;

public class ReservaDetailDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid SolicitanteId { get; set; }
    public Guid? DependenciaSolicitanteId { get; set; }
    public string TipoReserva { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public TimeOnly? HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public string TipoFranja { get; set; } = string.Empty;
    public string? ReglaRecurrencia { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int PrioridadAplicada { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
