namespace edificio_digital.Models.Reservas.PrioridadesReserva;

public class PrioridadReservaListItemDto
{
    public Guid Id { get; set; }
    public Guid? RolId { get; set; }
    public string? TipoUsuario { get; set; }
    public int NivelPrioridad { get; set; }
    public int AntelacionHoras { get; set; }
    public bool Activo { get; set; }
}
