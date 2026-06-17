using edificio_digital.Models.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public static class FranjaHorariaListItemMapper
{
    public static string Clave(int diaSemana, TimeOnly inicio, TimeOnly fin) =>
        $"{diaSemana}:{inicio:HH\\:mm}-{fin:HH\\:mm}";

    public static string Clave(FranjaHorariaListItemDto f) =>
        Clave(f.DiaSemana, f.HoraInicio, f.HoraFin);

    public static FranjaHorariaListItemDto Copiar(FranjaHorariaListItemDto f) => new()
    {
        Id = f.Id,
        DiaSemana = f.DiaSemana,
        HoraInicio = f.HoraInicio,
        HoraFin = f.HoraFin,
        TieneDisponibilidades = f.TieneDisponibilidades
    };

    public static FranjaHorariaListItemDto FromCreate(
        CrearFranjaHorariaRequestDto payload,
        Guid? id = null)
    {
        FranjaHorariaHoras.TryParse(payload.HoraInicio, out var inicio);
        FranjaHorariaHoras.TryParse(payload.HoraFin, out var fin);

        return new FranjaHorariaListItemDto
        {
            Id = id ?? Guid.NewGuid(),
            DiaSemana = payload.DiaSemana,
            HoraInicio = inicio,
            HoraFin = fin,
            TieneDisponibilidades = false
        };
    }

    public static FranjaHorariaListItemDto FromUpdate(
        Guid id,
        ActualizarFranjaHorariaRequestDto payload)
    {
        FranjaHorariaHoras.TryParse(payload.HoraInicio, out var inicio);
        FranjaHorariaHoras.TryParse(payload.HoraFin, out var fin);

        return new FranjaHorariaListItemDto
        {
            Id = id,
            DiaSemana = payload.DiaSemana,
            HoraInicio = inicio,
            HoraFin = fin,
            TieneDisponibilidades = false
        };
    }
}
