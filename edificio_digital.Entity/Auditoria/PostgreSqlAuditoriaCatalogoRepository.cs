using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria;
using Microsoft.EntityFrameworkCore;

namespace edificio_digital.Entity.Auditoria;

public class PostgreSqlAuditoriaCatalogoRepository(AppDbContext dbContext) : IAuditoriaCatalogoRepository
{
    public async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListCambiosRecientesAsync(
        int limite = 100,
        Guid? dependenciaAmbitoId = null,
        CancellationToken cancellationToken = default)
    {
        var cambios = new List<AuditoriaCatalogoCambio>();

        if (!dependenciaAmbitoId.HasValue)
        {
            cambios.AddRange(await ListSedesAsync(cancellationToken));
            cambios.AddRange(await ListEdificiosAsync(cancellationToken));
            cambios.AddRange(await ListPisosAsync(cancellationToken));
            cambios.AddRange(await ListDependenciasAsync(cancellationToken));
            cambios.AddRange(await ListTiposAmbienteAsync(cancellationToken));
            cambios.AddRange(await ListTiposEquipoAsync(cancellationToken));
        }

        cambios.AddRange(await ListAmbientesAsync(dependenciaAmbitoId, cancellationToken));

        if (dependenciaAmbitoId.HasValue)
            cambios.AddRange(await ListDependenciasAsync(dependenciaAmbitoId, cancellationToken));

        return cambios
            .OrderByDescending(x => x.ModificadoEn ?? x.CreadoEn ?? DateTime.MinValue)
            .Take(limite)
            .ToList();
    }

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListSedesAsync(CancellationToken ct) =>
        await dbContext.Sedes.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null)
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.Sedes,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListEdificiosAsync(CancellationToken ct) =>
        await dbContext.Edificios.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null)
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.Edificios,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListPisosAsync(CancellationToken ct) =>
        await dbContext.Pisos.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null)
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.Pisos,
                x.Id,
                x.Nombre ?? $"Piso {x.Numero}",
                x.Numero.ToString(),
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListDependenciasAsync(CancellationToken ct) =>
        await ListDependenciasAsync(dependenciaId: null, ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListDependenciasAsync(
        Guid? dependenciaId,
        CancellationToken ct)
    {
        var query = dbContext.Dependencias.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null);

        if (dependenciaId.HasValue)
            query = query.Where(x => x.Id == dependenciaId.Value);

        return await query
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.Dependencias,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);
    }

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListTiposAmbienteAsync(CancellationToken ct) =>
        await dbContext.TiposAmbiente.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null)
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.TiposAmbiente,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListTiposEquipoAsync(CancellationToken ct) =>
        await dbContext.TiposEquipo.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null)
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.TiposEquipo,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);

    private async Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListAmbientesAsync(
        Guid? dependenciaAmbitoId,
        CancellationToken ct)
    {
        var query = dbContext.Ambientes.AsNoTracking()
            .Where(x => x.CreadoEn != null || x.ModificadoEn != null);

        if (dependenciaAmbitoId.HasValue)
            query = query.Where(x => x.DependenciaId == dependenciaAmbitoId.Value);

        return await query
            .Select(x => new AuditoriaCatalogoCambio(
                AuditoriaCatalogoEntidades.Ambientes,
                x.Id,
                x.Nombre,
                x.Codigo,
                x.CreadoEn,
                x.CreadoPorUsuarioId,
                x.ModificadoEn,
                x.ModificadoPorUsuarioId))
            .ToListAsync(ct);
    }
}
