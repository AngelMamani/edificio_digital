using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria;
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
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BitacoraAuditoria.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tabla))
            query = query.Where(x => x.Tabla == tabla);

        if (actorUsuarioId.HasValue)
            query = query.Where(x => x.ActorUsuarioId == actorUsuarioId.Value);

        if (dependenciaAmbitoId.HasValue)
            query = AplicarFiltroDependencia(query, dependenciaAmbitoId.Value);

        if (desde.HasValue)
            query = query.Where(x => x.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.FechaHora <= hasta.Value);

        return await query
            .OrderByDescending(x => x.FechaHora)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> PerteneceADependenciaAsync(
        Guid id,
        Guid dependenciaId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BitacoraAuditoria.AsNoTracking().Where(x => x.Id == id);
        query = AplicarFiltroDependencia(query, dependenciaId);
        return await query.AnyAsync(cancellationToken);
    }

    private IQueryable<EntityBitacora> AplicarFiltroDependencia(
        IQueryable<EntityBitacora> query,
        Guid dependenciaId)
    {
        var actoresDependencia = dbContext.Usuarios
            .Where(u => u.DependenciaId == dependenciaId)
            .Select(u => u.Id);

        return query.Where(x =>
            (x.ActorUsuarioId != null && actoresDependencia.Contains(x.ActorUsuarioId.Value)) ||
            (x.Tabla == AuditoriaTablas.Reservas &&
             dbContext.Reservas.Any(r =>
                 r.Id.ToString().ToLower() == x.RegistroId.ToLower() &&
                 dbContext.Ambientes.Any(a => a.Id == r.AmbienteId && a.DependenciaId == dependenciaId))) ||
            (x.Tabla == AuditoriaTablas.Ambientes &&
             dbContext.Ambientes.Any(a =>
                 a.Id.ToString().ToLower() == x.RegistroId.ToLower() &&
                 a.DependenciaId == dependenciaId)));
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
