using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public static class AmbienteListItemMapper
{
    public static string Clave(Guid pisoId, string codigo) =>
        $"{pisoId:N}|{codigo.Trim().ToUpperInvariant()}";

    public static AmbienteListItemDto Copiar(AmbienteListItemDto a) => new()
    {
        Id = a.Id,
        PisoId = a.PisoId,
        PisoNumero = a.PisoNumero,
        EdificioEtiqueta = a.EdificioEtiqueta,
        DependenciaId = a.DependenciaId,
        Codigo = a.Codigo,
        Nombre = a.Nombre,
        Tipo = a.Tipo,
        AforoMaximo = a.AforoMaximo,
        Estado = a.Estado,
        Publicable = a.Publicable,
        TieneReservas = a.TieneReservas
    };

    public static AmbienteListItemDto FromCreateRequest(CrearAmbienteRequestDto payload) => new()
    {
        Id = Guid.NewGuid(),
        PisoId = payload.PisoId,
        DependenciaId = payload.DependenciaId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Tipo = payload.Tipo,
        AforoMaximo = payload.AforoMaximo,
        Estado = AmbienteEstados.Activo,
        Publicable = payload.Publicable
    };

    public static AmbienteListItemDto FromUpdate(Guid id, ActualizarAmbienteRequestDto payload) => new()
    {
        Id = id,
        PisoId = payload.PisoId,
        DependenciaId = payload.DependenciaId,
        Codigo = payload.Codigo.Trim().ToUpperInvariant(),
        Nombre = payload.Nombre.Trim(),
        Tipo = payload.Tipo,
        AforoMaximo = payload.AforoMaximo,
        Estado = AmbienteEstados.Activo,
        Publicable = payload.Publicable
    };

    public static AmbienteListItemDto FromDetail(Guid id, AmbienteDetailDto detalle) => new()
    {
        Id = id,
        PisoId = detalle.PisoId,
        PisoNumero = detalle.PisoNumero,
        EdificioEtiqueta = detalle.EdificioEtiqueta,
        DependenciaId = detalle.DependenciaId,
        Codigo = detalle.Codigo,
        Nombre = detalle.Nombre,
        Tipo = detalle.Tipo,
        AforoMaximo = detalle.AforoMaximo,
        Estado = detalle.Estado,
        Publicable = detalle.Publicable
    };
}
