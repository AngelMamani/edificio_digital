using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Client.Services.Estructura.TiposEquipo;

public static class TipoEquipoListItemMapper
{
    public static string Clave(string codigo) => codigo.Trim().ToUpperInvariant();

    public static TipoEquipoListItemDto Copiar(TipoEquipoListItemDto t) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre,
        TieneAmbientes = t.TieneAmbientes
    };

    public static TipoEquipoListItemDto FromCreateRequest(CrearTipoEquipoRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TieneAmbientes = false
    };

    public static TipoEquipoListItemDto FromUpdate(Guid id, ActualizarTipoEquipoRequestDto payload, bool tieneAmbientes) => new()
    {
        Id = id,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TieneAmbientes = tieneAmbientes
    };

    public static TipoEquipoListItemDto FromDetail(Guid id, TipoEquipoDetailDto detalle, bool tieneAmbientes) => new()
    {
        Id = id,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        TieneAmbientes = tieneAmbientes
    };
}
