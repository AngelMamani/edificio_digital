using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Services.Estructura.Sedes;

public static class SedeListItemMapper
{
    public static SedeListItemDto Copiar(SedeListItemDto s) => new()
    {
        Id = s.Id,
        Codigo = s.Codigo,
        Nombre = s.Nombre,
        Direccion = s.Direccion,
        Activo = s.Activo,
        TieneEdificios = s.TieneEdificios
    };

    public static SedeListItemDto FromCreateRequest(CrearSedeRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Direccion = string.IsNullOrWhiteSpace(payload.Direccion) ? null : payload.Direccion.Trim(),
        Activo = payload.Activo
    };

    public static SedeListItemDto FromUpdate(Guid id, ActualizarSedeRequestDto payload) => new()
    {
        Id = id,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Direccion = string.IsNullOrWhiteSpace(payload.Direccion) ? null : payload.Direccion.Trim(),
        Activo = payload.Activo
    };

    public static SedeListItemDto FromDetail(Guid id, SedeDetailDto detalle) => new()
    {
        Id = id,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        Direccion = detalle.Direccion,
        Activo = detalle.Activo
    };
}
