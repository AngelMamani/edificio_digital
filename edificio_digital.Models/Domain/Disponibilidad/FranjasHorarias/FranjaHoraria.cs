namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Catálogo de franjas horarias reutilizables (RF08/RF09). Tabla BD: seguridad.franjas_horarias.
public class FranjaHoraria
{
    public Guid Id { get; set; }
    public int DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }

    // Duración en minutos (útil para validaciones en Application).
    public int DuracionMinutos =>
        (int)(HoraFin - HoraInicio).TotalMinutes;

    // Reglas estables de la franja antes de persistir.
    public string? ValidarDatosBasicos()
    {
        if (!FranjaHorariaDiasSemana.EsValido(DiaSemana))
            return "El día de la semana debe estar entre 1 (lunes) y 7 (domingo).";

        if (HoraFin <= HoraInicio)
            return "La hora de fin debe ser posterior a la hora de inicio.";

        return null;
    }
}
