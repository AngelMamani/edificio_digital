using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Dependencias;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Models.Estructura.Pisos;
using static edificio_digital.Client.Views.Admin.Ambientes.AmbienteFormFields;

namespace edificio_digital.Client.Views.Admin.Ambientes;

internal static class AmbienteSelectOptionsBuilder
{
    public static IReadOnlyList<OpcionSelect> EdificiosActivos(IReadOnlyList<EdificioListItemDto> edificios) =>
        edificios
            .Where(e => e.Activo)
            .Select(e => new OpcionSelect(e.Id, EstructuraDisplayLabels.Edificio(e.Codigo, e.Nombre)))
            .OrderBy(x => x.Etiqueta)
            .ToList();

    public static IReadOnlyList<OpcionSelect> PisosDeEdificio(
        Guid edificioId,
        IReadOnlyList<PisoListItemDto> pisos) =>
        pisos
            .Where(p => p.EdificioId == edificioId && p.Activo)
            .OrderBy(p => p.Numero)
            .Select(p => new OpcionSelect(p.Id, $"Piso {p.Numero}"))
            .ToList();

    public static IReadOnlyList<OpcionSelect> DependenciasDeSede(
        Guid sedeId,
        IReadOnlyList<DependenciaListItemDto> dependencias) =>
        dependencias
            .Where(d => d.SedeId == sedeId && d.Activo)
            .Select(d => new OpcionSelect(d.Id, EstructuraDisplayLabels.Dependencia(d.Codigo, d.Nombre)))
            .OrderBy(x => x.Etiqueta)
            .ToList();

    public static IReadOnlyList<OpcionSelect> Dependencias(IReadOnlyList<DependenciaListItemDto> dependencias) =>
        dependencias
            .Where(d => d.Activo)
            .Select(d => new OpcionSelect(d.Id, EstructuraDisplayLabels.Dependencia(d.Codigo, d.Nombre)))
            .OrderBy(x => x.Etiqueta)
            .ToList();
}
