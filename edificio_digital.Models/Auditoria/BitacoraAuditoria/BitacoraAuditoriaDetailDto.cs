namespace edificio_digital.Models.Auditoria.BitacoraAuditoria;

public class BitacoraAuditoriaDetailDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Tabla { get; set; } = string.Empty;
    public string RegistroId { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? ValoresAnterioresJson { get; set; }
    public string? ValoresNuevosJson { get; set; }
    public string? DireccionIp { get; set; }
    public string? AgenteUsuario { get; set; }
    public Guid? ActorUsuarioId { get; set; }
    public string? ActorNombre { get; set; }
}
