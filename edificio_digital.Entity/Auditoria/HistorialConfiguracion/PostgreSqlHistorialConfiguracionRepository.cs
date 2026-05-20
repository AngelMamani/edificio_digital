using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion.HistorialConfiguracion;
using EntityHistorial = edificio_digital.Entity.Model.HistorialConfiguracion;

namespace edificio_digital.Entity.Auditoria.HistorialConfiguracion;

public class PostgreSqlHistorialConfiguracionRepository(AppDbContext dbContext)
    : IHistorialConfiguracionRepository, IHistorialConfiguracionQueryRepository, IHistorialConfiguracionCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        string? modulo = null,
        string? claveConfiguracion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialConfiguracion.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(modulo))
            query = query.Where(x => x.Modulo == modulo);

        if (!string.IsNullOrWhiteSpace(claveConfiguracion))
            query = query.Where(x => x.ClaveConfiguracion == claveConfiguracion);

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
        await dbContext.HistorialConfiguracion
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialConfiguracion.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Modulo = x.Modulo,
        ClaveConfiguracion = x.ClaveConfiguracion,
        ValorAnterior = x.ValorAnterior,
        ValorNuevo = x.ValorNuevo,
        Accion = x.Accion,
        EjecutadoPor = x.EjecutadoPor,
        Observacion = x.Observacion
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Modulo = x.Modulo,
        ClaveConfiguracion = x.ClaveConfiguracion,
        ValorAnterior = x.ValorAnterior,
        ValorNuevo = x.ValorNuevo,
        Accion = x.Accion,
        EjecutadoPor = x.EjecutadoPor,
        Observacion = x.Observacion
    };
}
