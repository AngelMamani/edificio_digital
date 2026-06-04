using edificio_digital.Models.Domain.Estructura.TiposAmbiente;

namespace edificio_digital.Models.Domain.Estructura.Ambientes;

/// <summary>Constantes de conveniencia; el catálogo autoritativo está en <see cref="TipoAmbienteCatalogoSeed"/> y BD.</summary>
public static class AmbienteTipos
{
    public const string Aula = TipoAmbienteCatalogoSeed.Aula;
    public const string Laboratorio = TipoAmbienteCatalogoSeed.Laboratorio;
    public const string Auditorio = TipoAmbienteCatalogoSeed.Auditorio;
}
