using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;
using Microsoft.EntityFrameworkCore;
using DomainBitacora = edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria.BitacoraAuditoria;
using EntityBitacora = edificio_digital.Entity.Model.BitacoraAuditoria;

namespace edificio_digital.Entity.Auditoria.BitacoraAuditoria;

public class PostgreSqlBitacoraAuditoriaRepository(AppDbContext dbContext)
    : IBitacoraAuditoriaRepository, IBitacoraAuditoriaQueryRepository, IBitacoraAuditoriaCommandRepository
{
    public async Task<IReadOnlyList<DomainBitacora>> ListAsync(
        string? tabla = null,
        Guid? actorUsuarioId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BitacoraAuditoria.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tabla))
            query = query.Where(x => x.Tabla == tabla);

        if (actorUsuarioId.HasValue)
            query = query.Where(x => x.ActorUsuarioId == actorUsuarioId.Value);

        if (desde.HasValue)
            query = query.Where(x => x.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.FechaHora <= hasta.Value);

        return await query
            .OrderByDescending(x => x.FechaHora)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainBitacora?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.BitacoraAuditoria
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainBitacora registro, CancellationToken cancellationToken = default)
    {
        dbContext.BitacoraAuditoria.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainBitacora MapToDomain(EntityBitacora x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Tabla = x.Tabla,
        RegistroId = x.RegistroId,
        Accion = x.Accion,
        ValoresAnterioresJson = x.ValoresAnterioresJson,
        ValoresNuevosJson = x.ValoresNuevosJson,
        DireccionIp = x.DireccionIp,
        AgenteUsuario = x.AgenteUsuario,
        ActorUsuarioId = x.ActorUsuarioId
    };

    private static EntityBitacora MapToEntity(DomainBitacora x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        Tabla = x.Tabla,
        RegistroId = x.RegistroId,
        Accion = x.Accion,
        ValoresAnterioresJson = x.ValoresAnterioresJson,
        ValoresNuevosJson = x.ValoresNuevosJson,
        DireccionIp = x.DireccionIp,
        AgenteUsuario = x.AgenteUsuario,
        ActorUsuarioId = x.ActorUsuarioId
    };
}
