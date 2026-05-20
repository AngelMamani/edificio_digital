using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal.HistorialMovimientoGlobal;
using EntityHistorial = edificio_digital.Entity.Model.HistorialMovimientoGlobal;

namespace edificio_digital.Entity.Auditoria.HistorialMovimientoGlobal;

public class PostgreSqlHistorialMovimientoGlobalRepository(AppDbContext dbContext)
    : IHistorialMovimientoGlobalRepository, IHistorialMovimientoGlobalQueryRepository, IHistorialMovimientoGlobalCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        string? entidad = null,
        string? entidadId = null,
        string? accion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialMovimientoGlobal.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(entidad))
            query = query.Where(x => x.Entidad == entidad);

        if (!string.IsNullOrWhiteSpace(entidadId))
            query = query.Where(x => x.EntidadId == entidadId);

        if (!string.IsNullOrWhiteSpace(accion))
            query = query.Where(x => x.Accion == accion);

        if (desde.HasValue)
            query = query.Where(x => x.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.FechaHora <= hasta.Value);

        return await query
            .OrderByDescending(x => x.FechaHora)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainHistorial?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.HistorialMovimientoGlobal
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialMovimientoGlobal.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Entidad = x.Entidad,
        EntidadId = x.EntidadId,
        Accion = x.Accion,
        CreadoPor = x.CreadoPor,
        ModificadoPor = x.ModificadoPor,
        EliminadoPor = x.EliminadoPor,
        Motivo = x.Motivo,
        DetalleJson = x.DetalleJson
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Entidad = x.Entidad,
        EntidadId = x.EntidadId,
        Accion = x.Accion,
        CreadoPor = x.CreadoPor,
        ModificadoPor = x.ModificadoPor,
        EliminadoPor = x.EliminadoPor,
        Motivo = x.Motivo,
        DetalleJson = x.DetalleJson
    };
}
