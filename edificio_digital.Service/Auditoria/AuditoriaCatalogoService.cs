using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Auditoria;
using edificio_digital.Models.Domain.Usuarios;

namespace edificio_digital.Service.Auditoria;

public class AuditoriaCatalogoService(
    IAuditoriaCatalogoRepository auditoriaCatalogoRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IAuditoriaCatalogoService
{
    public async Task<IReadOnlyList<AuditoriaCatalogoCambioDto>> ListCambiosRecientesAsync(
        int limite = 100,
        Guid? dependenciaAmbitoId = null,
        CancellationToken cancellationToken = default)
    {
        var cambios = await auditoriaCatalogoRepository.ListCambiosRecientesAsync(
            limite, dependenciaAmbitoId, cancellationToken);

        var nombres = await CargarNombresUsuariosAsync(cambios, cancellationToken);

        return cambios.Select(c => new AuditoriaCatalogoCambioDto
        {
            Entidad = c.Entidad,
            RegistroId = c.RegistroId,
            RegistroNombre = c.RegistroNombre,
            RegistroCodigo = c.RegistroCodigo,
            CreadoEn = c.CreadoEn,
            CreadoPorNombre = ResolverNombre(c.CreadoPorUsuarioId, nombres),
            ModificadoEn = c.ModificadoEn,
            ModificadoPorNombre = ResolverNombre(c.ModificadoPorUsuarioId, nombres)
        }).ToList();
    }

    private async Task<IReadOnlyDictionary<Guid, string>> CargarNombresUsuariosAsync(
        IReadOnlyList<AuditoriaCatalogoCambio> cambios,
        CancellationToken cancellationToken)
    {
        var ids = cambios
            .SelectMany(c => new[] { c.CreadoPorUsuarioId, c.ModificadoPorUsuarioId })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        var map = new Dictionary<Guid, string>();
        foreach (var id in ids)
        {
            var usuario = await usuarioQueryRepository.GetByIdAsync(id, cancellationToken);
            if (usuario is not null)
                map[id] = usuario.NombreCompleto;
        }

        return map;
    }

    private static string? ResolverNombre(Guid? id, IReadOnlyDictionary<Guid, string> nombres) =>
        id is Guid usuarioId && nombres.TryGetValue(usuarioId, out var nombre) ? nombre : null;
}
