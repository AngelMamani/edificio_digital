using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;
using Microsoft.EntityFrameworkCore;
using DomainBloqueo = edificio_digital.Models.Domain.Recursos.BloqueosAmbiente.BloqueoAmbiente;
using EntityBloqueo = edificio_digital.Entity.Model.BloqueoAmbiente;

namespace edificio_digital.Entity.Recursos.BloqueosAmbiente;

public class PostgreSqlBloqueoAmbienteRepository(AppDbContext dbContext)
    : IBloqueoAmbienteRepository, IBloqueoAmbienteQueryRepository, IBloqueoAmbienteCommandRepository
{
    public async Task<IReadOnlyList<DomainBloqueo>> ListAsync(
        Guid? ambienteId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BloqueosAmbiente.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (soloActivos)
            query = query.Where(x => x.Activo && x.DesbloqueadoEn == null);

        return await query
            .OrderByDescending(x => x.BloqueadoEn)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainBloqueo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.BloqueosAmbiente
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExisteBloqueoVigenteEnAmbienteAsync(
        Guid ambienteId,
        Guid? excludeBloqueoId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BloqueosAmbiente.AsNoTracking()
            .Where(x => x.AmbienteId == ambienteId && x.Activo && x.DesbloqueadoEn == null);

        if (excludeBloqueoId.HasValue)
            query = query.Where(x => x.Id != excludeBloqueoId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainBloqueo bloqueo, CancellationToken cancellationToken = default)
    {
        dbContext.BloqueosAmbiente.Add(MapToEntity(bloqueo));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RegistrarDesbloqueoAsync(
        Guid bloqueoId,
        Guid desbloqueadoPorUsuarioId,
        string motivoDesbloqueo,
        DateTime desbloqueadoEn,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.BloqueosAmbiente.FirstOrDefaultAsync(x => x.Id == bloqueoId, cancellationToken)
            ?? throw new InvalidOperationException("Bloqueo no encontrado.");

        entity.DesbloqueadoPorUsuarioId = desbloqueadoPorUsuarioId;
        entity.MotivoDesbloqueo = motivoDesbloqueo;
        entity.DesbloqueadoEn = desbloqueadoEn;
        entity.Activo = false;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainBloqueo MapToDomain(EntityBloqueo x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        BloqueadoPorUsuarioId = x.BloqueadoPorUsuarioId,
        MotivoBloqueo = x.MotivoBloqueo,
        BloqueadoEn = x.BloqueadoEn,
        DesbloqueadoPorUsuarioId = x.DesbloqueadoPorUsuarioId,
        MotivoDesbloqueo = x.MotivoDesbloqueo,
        DesbloqueadoEn = x.DesbloqueadoEn,
        Activo = x.Activo
    };

    private static EntityBloqueo MapToEntity(DomainBloqueo x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        BloqueadoPorUsuarioId = x.BloqueadoPorUsuarioId,
        MotivoBloqueo = x.MotivoBloqueo,
        BloqueadoEn = x.BloqueadoEn,
        DesbloqueadoPorUsuarioId = x.DesbloqueadoPorUsuarioId,
        MotivoDesbloqueo = x.MotivoDesbloqueo,
        DesbloqueadoEn = x.DesbloqueadoEn,
        Activo = x.Activo
    };
}
