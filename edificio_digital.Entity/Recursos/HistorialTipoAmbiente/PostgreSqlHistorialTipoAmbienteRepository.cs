using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente.HistorialTipoAmbiente;
using EntityHistorial = edificio_digital.Entity.Model.HistorialTipoAmbiente;

namespace edificio_digital.Entity.Recursos.HistorialTipoAmbiente;

public class PostgreSqlHistorialTipoAmbienteRepository(AppDbContext dbContext)
    : IHistorialTipoAmbienteRepository, IHistorialTipoAmbienteQueryRepository, IHistorialTipoAmbienteCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialTiposAmbiente.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        return await query
            .OrderByDescending(x => x.FechaCambio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainHistorial?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.HistorialTiposAmbiente
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialTiposAmbiente.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        TipoAnterior = x.TipoAnterior,
        TipoNuevo = x.TipoNuevo,
        MotivoCambio = x.MotivoCambio,
        FechaCambio = x.FechaCambio
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        TipoAnterior = x.TipoAnterior,
        TipoNuevo = x.TipoNuevo,
        MotivoCambio = x.MotivoCambio,
        FechaCambio = x.FechaCambio
    };
}
