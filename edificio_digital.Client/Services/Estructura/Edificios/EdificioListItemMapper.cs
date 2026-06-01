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
        TotalPisos = e.TotalPisos,
        Activo = e.Activo,
        TienePisos = e.TienePisos,
        TieneAmbientes = e.TieneAmbientes
    };

    public static EdificioListItemDto FromCreateRequest(CrearEdificioRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TotalPisos = payload.TotalPisos,
        Activo = payload.Activo,
        TienePisos = payload.TotalPisos > 0
    };

    public static EdificioListItemDto FromUpdate(Guid id, ActualizarEdificioRequestDto payload) => new()
    {
        Id = id,
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        TotalPisos = payload.TotalPisos,
        Activo = payload.Activo
    };

    public static EdificioListItemDto FromDetail(Guid id, EdificioDetailDto detalle) => new()
    {
        Id = id,
        SedeId = detalle.SedeId,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        TotalPisos = detalle.TotalPisos,
        Activo = detalle.Activo
    };
}
