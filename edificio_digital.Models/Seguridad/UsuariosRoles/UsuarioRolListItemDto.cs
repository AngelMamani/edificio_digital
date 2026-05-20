namespace edificio_digital.Models.Seguridad.UsuariosRoles;

public class UsuarioRolListItemDto
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid RolId { get; set; }
    public DateTime VigenciaDesde { get; set; }
    public DateTime? VigenciaHasta { get; set; }
}
