using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Reservas.PrioridadesReserva;
using Microsoft.EntityFrameworkCore;
using DomainPrioridad = edificio_digital.Models.Domain.Reservas.PrioridadesReserva.PrioridadReserva;
using EntityPrioridad = edificio_digital.Entity.Model.PrioridadReserva;

namespace edificio_digital.Entity.Reservas.PrioridadesReserva;

public class PostgreSqlPrioridadReservaRepository(AppDbContext dbContext)
    : IPrioridadReservaRepository, IPrioridadReservaQueryRepository, IPrioridadReservaCommandRepository
{
    public async Task<IReadOnlyList<DomainPrioridad>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.PrioridadesReserva.AsNoTracking();

        if (soloActivas)
            query = query.Where(x => x.Activo);

        return await query
            .OrderByDescending(x => x.NivelPrioridad)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainPrioridad?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.PrioridadesReserva
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DomainPrioridad?> GetActivaPorRolAsync(Guid rolId, CancellationToken cancellationToken = default) =>
        await dbContext.PrioridadesReserva
            .AsNoTracking()
            .Where(x => x.Activo && x.RolId == rolId)
            .OrderByDescending(x => x.NivelPrioridad)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DomainPrioridad?> GetActivaPorTipoUsuarioAsync(
        string tipoUsuario,
        CancellationToken cancellationToken = default) =>
        await dbContext.PrioridadesReserva
            .AsNoTracking()
            .Where(x => x.Activo && x.TipoUsuario == tipoUsuario)
            .OrderByDescending(x => x.NivelPrioridad)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainPrioridad prioridad, CancellationToken cancellationToken = default)
    {
        dbContext.PrioridadesReserva.Add(MapToEntity(prioridad));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainPrioridad prioridad, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.PrioridadesReserva.FirstOrDefaultAsync(x => x.Id == prioridad.Id, cancellationToken)
            ?? throw new InvalidOperationException("Prioridad de reserva no encontrada.");

        entity.RolId = prioridad.RolId;
        entity.TipoUsuario = prioridad.TipoUsuario;
        entity.NivelPrioridad = prioridad.NivelPrioridad;
        entity.AntelacionHoras = prioridad.AntelacionHoras;
        entity.Activo = prioridad.Activo;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActivoAsync(Guid prioridadId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.PrioridadesReserva.FirstOrDefaultAsync(x => x.Id == prioridadId, cancellationToken)
            ?? throw new InvalidOperationException("Prioridad de reserva no encontrada.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainPrioridad MapToDomain(EntityPrioridad x) => new()
    {
        Id = x.Id,
        RolId = x.RolId,
        TipoUsuario = x.TipoUsuario,
        NivelPrioridad = x.NivelPrioridad,
        AntelacionHoras = x.AntelacionHoras,
        Activo = x.Activo
    };

    private static EntityPrioridad MapToEntity(DomainPrioridad x) => new()
    {
        Id = x.Id,
        RolId = x.RolId,
        TipoUsuario = x.TipoUsuario,
        NivelPrioridad = x.NivelPrioridad,
        AntelacionHoras = x.AntelacionHoras,
        Activo = x.Activo
    };
}
