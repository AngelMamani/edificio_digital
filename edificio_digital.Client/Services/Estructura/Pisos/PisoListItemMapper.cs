using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Client.Services.Estructura.Pisos;

public static class PisoListItemMapper
{
    public static string Clave(Guid edificioId, int numero) =>
        $"{edificioId:N}|{numero}";

    public static PisoListItemDto Copiar(PisoListItemDto p) => new()
    {
        Id = p.Id,
        EdificioId = p.EdificioId,
        Numero = p.Numero,
        Nombre = p.Nombre,
        Activo = p.Activo,
        TieneAmbientes = p.TieneAmbientes
    };

    public static PisoListItemDto FromCreateRequest(CrearPisoRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        EdificioId = payload.EdificioId,
        Numero = payload.Numero,
        Activo = true
    };

    public static PisoListItemDto FromUpdate(Guid id, ActualizarPisoRequestDto payload) => new()
    {
        Id = id,
        EdificioId = payload.EdificioId,
        Numero = payload.Numero,
        Activo = true
    };

    public static PisoListItemDto FromDetail(Guid id, PisoDetailDto detalle) => new()
    {
        Id = id,
        EdificioId = detalle.EdificioId,
        Numero = detalle.Numero,
        Nombre = detalle.Nombre,
        Activo = detalle.Activo
    };
}
