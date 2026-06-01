using edificio_digital.Models.Estructura.Dependencias;

namespace edificio_digital.Client.Services.Estructura.Dependencias;

public static class DependenciaListItemMapper
{
    public static string Clave(Guid sedeId, string codigo) =>
        $"{sedeId:N}|{codigo.Trim().ToUpperInvariant()}";

    public static DependenciaListItemDto Copiar(DependenciaListItemDto d) => new()
    {
        Id = d.Id,
        SedeId = d.SedeId,
        Codigo = d.Codigo,
        Nombre = d.Nombre,
        Tipo = d.Tipo,
        Activo = d.Activo,
        TieneAmbientes = d.TieneAmbientes
    };

    public static DependenciaListItemDto FromCreateRequest(CrearDependenciaRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Tipo = payload.Tipo,
        Activo = true
    };

    public static DependenciaListItemDto FromUpdate(Guid id, ActualizarDependenciaRequestDto payload) => new()
    {
        Id = id,
        SedeId = payload.SedeId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Tipo = payload.Tipo,
        Activo = true
    };

    public static DependenciaListItemDto FromDetail(Guid id, DependenciaDetailDto detalle) => new()
    {
        Id = id,
        SedeId = detalle.SedeId,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        Tipo = detalle.Tipo,
        Activo = detalle.Activo
    };
}
