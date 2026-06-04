using edificio_digital.Models.Common;
using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public static class AmbienteUbicacionHelper
{
    public static void AplicarDesdePiso(
        AmbienteListItemDto ambiente,
        IReadOnlyList<PisoListItemDto> pisos,
        IReadOnlyList<EdificioListItemDto> edificios)
    {
        var piso = pisos.FirstOrDefault(x => x.Id == ambiente.PisoId);
        if (piso is null)
            return;

        ambiente.PisoNumero = piso.Numero;
        var edificio = edificios.FirstOrDefault(x => x.Id == piso.EdificioId);
        ambiente.EdificioEtiqueta = edificio is null
            ? "—"
            : EstructuraDisplayLabels.Edificio(edificio.Codigo, edificio.Nombre);
    }

    public static string FormatearUbicacion(AmbienteListItemDto a) =>
        string.IsNullOrWhiteSpace(a.EdificioEtiqueta)
            ? $"Piso {a.PisoNumero}"
            : $"{a.EdificioEtiqueta} · Piso {a.PisoNumero}";

    public static string FormatearUbicacion(int pisoNumero, string edificioEtiqueta) =>
        string.IsNullOrWhiteSpace(edificioEtiqueta) || edificioEtiqueta == "—"
            ? $"Piso {pisoNumero}"
            : $"{edificioEtiqueta} · Piso {pisoNumero}";
}
