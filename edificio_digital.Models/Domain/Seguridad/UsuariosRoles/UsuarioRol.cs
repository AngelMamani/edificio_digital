namespace edificio_digital.Models.Domain.Seguridad.UsuariosRoles;

// Asignación de rol a usuario con vigencia. Tabla BD: usuario.usuarios_roles.
public class UsuarioRol
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid RolId { get; set; }
    public DateTime VigenciaDesde { get; set; }
    public DateTime? VigenciaHasta { get; set; }

    public bool EstaVigenteEn(DateTime instante) =>
        instante >= VigenciaDesde && (VigenciaHasta is null || instante <= VigenciaHasta);

    public string? ValidarDatosBasicos()
    {
        if (UsuarioId == Guid.Empty)
            return "El usuario es obligatorio.";

        if (RolId == Guid.Empty)
            return "El rol es obligatorio.";

        if (VigenciaDesde == default)
            return "La vigencia desde es obligatoria.";

        if (VigenciaHasta is not null && VigenciaHasta < VigenciaDesde)
            return "La vigencia hasta no puede ser anterior a la vigencia desde.";

        return null;
    }
}
