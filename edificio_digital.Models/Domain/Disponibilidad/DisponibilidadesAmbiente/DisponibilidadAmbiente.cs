namespace edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;

// Ventana de disponibilidad de un ambiente en una franja (RF08). Tabla BD: seguridad.disponibilidades_ambiente.
public class DisponibilidadAmbiente
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid FranjaHorariaId { get; set; }
    public DateOnly VigenciaDesde { get; set; }
    public DateOnly? VigenciaHasta { get; set; }
    public bool Disponible { get; set; } = true;

    // Indica si la regla aplica en una fecha concreta.
    public bool EstaVigenteEn(DateOnly fecha) =>
        fecha >= VigenciaDesde && (VigenciaHasta is null || fecha <= VigenciaHasta);

    // Reglas al crear o actualizar una disponibilidad.
    public string? ValidarDatosBasicos()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (FranjaHorariaId == Guid.Empty)
            return "La franja horaria es obligatoria.";

        if (VigenciaDesde == default)
            return "La vigencia desde es obligatoria.";

        if (VigenciaHasta is not null && VigenciaHasta < VigenciaDesde)
            return "La vigencia hasta no puede ser anterior a la vigencia desde.";

        return null;
    }
}
