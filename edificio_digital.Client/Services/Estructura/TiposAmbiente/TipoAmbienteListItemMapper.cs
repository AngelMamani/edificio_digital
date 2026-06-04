using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Client.Services.Estructura.TiposAmbiente;

public static class TipoAmbienteListItemMapper
{
    public static string Clave(string codigo) => codigo.Trim().ToUpperInvariant();

    public static TipoAmbienteListItemDto Copiar(TipoAmbienteListItemDto t) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre,
        TieneAmbientes = t.TieneAmbientes
    };

    public static TipoAmbienteListItemDto FromCreateRequest(CrearTipoAmbienteRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TieneAmbientes = false
    };

    public static TipoAmbienteListItemDto FromUpdate(Guid id, ActualizarTipoAmbienteRequestDto payload, bool tieneAmbientes) => new()
    {
        Id = id,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TieneAmbientes = tieneAmbientes
    };

    public static TipoAmbienteListItemDto FromDetail(Guid id, TipoAmbienteDetailDto detalle, bool tieneAmbientes) => new()
    {
        Id = id,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        TieneAmbientes = tieneAmbientes
    };
}
