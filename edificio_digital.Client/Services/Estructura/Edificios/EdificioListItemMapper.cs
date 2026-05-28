using edificio_digital.Models.Estructura.Edificios;

namespace edificio_digital.Client.Services.Estructura.Edificios;

public static class EdificioListItemMapper
{
    public static string Clave(Guid sedeId, string codigo) =>
        $"{sedeId:N}|{codigo.Trim().ToUpperInvariant()}";

    public static EdificioListItemDto Copiar(EdificioListItemDto e) => new()
    {
        Id = e.Id,
        SedeId = e.SedeId,
        Codigo = e.Codigo,
        Nombre = e.Nombre,
        Activo = e.Activo,
        TienePisos = e.TienePisos
    };

    public static EdificioListItemDto FromCreateRequest(CrearEdificioRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Activo = payload.Activo
    };

    public static EdificioListItemDto FromUpdate(Guid id, ActualizarEdificioRequestDto payload) => new()
    {
        Id = id,
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Activo = payload.Activo
    };

    public static EdificioListItemDto FromDetail(Guid id, EdificioDetailDto detalle) => new()
    {
        Id = id,
        SedeId = detalle.SedeId,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        Activo = detalle.Activo
    };
}
