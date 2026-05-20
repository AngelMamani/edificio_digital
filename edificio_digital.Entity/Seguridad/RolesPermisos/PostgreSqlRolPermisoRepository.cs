using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Seguridad.RolesPermisos;
using Microsoft.EntityFrameworkCore;
using DomainRolPermiso = edificio_digital.Models.Domain.Seguridad.RolesPermisos.RolPermiso;
using EntityRolPermiso = edificio_digital.Entity.Model.RolPermiso;

namespace edificio_digital.Entity.Seguridad.RolesPermisos;

// Persistencia PostgreSQL de la tabla puente roles_permisos.
public class PostgreSqlRolPermisoRepository(AppDbContext dbContext)
    : IRolPermisoRepository, IRolPermisoQueryRepository, IRolPermisoCommandRepository
{
    public async Task<IReadOnlyList<DomainRolPermiso>> ListAsync(
        Guid? rolId = null,
        Guid? permisoId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.RolesPermisos.AsNoTracking();

        if (rolId.HasValue)
            query = query.Where(x => x.RolId == rolId.Value);

        if (permisoId.HasValue)
            query = query.Where(x => x.PermisoId == permisoId.Value);

        return await query
            .OrderBy(x => x.RolId)
            .ThenBy(x => x.PermisoId)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainRolPermiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.RolesPermisos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsAsignacionAsync(
        Guid rolId,
        Guid permisoId,
        Guid? excludeRolPermisoId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.RolesPermisos.AsNoTracking()
            .Where(x => x.RolId == rolId && x.PermisoId == permisoId);

        if (excludeRolPermisoId.HasValue)
            query = query.Where(x => x.Id != excludeRolPermisoId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> ListPermisoIdsPorRolAsync(
        Guid rolId,
        CancellationToken cancellationToken = default) =>
        await dbContext.RolesPermisos
            .AsNoTracking()
            .Where(x => x.RolId == rolId)
            .OrderBy(x => x.PermisoId)
            .Select(x => x.PermisoId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(DomainRolPermiso asignacion, CancellationToken cancellationToken = default)
    {
        dbContext.RolesPermisos.Add(MapToEntity(asignacion));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Guid rolPermisoId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.RolesPermisos.FirstOrDefaultAsync(x => x.Id == rolPermisoId, cancellationToken)
            ?? throw new InvalidOperationException("Asignación rol-permiso no encontrada.");

        dbContext.RolesPermisos.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ReemplazarPermisosDelRolAsync(
        Guid rolId,
        IReadOnlyList<Guid> permisoIds,
        CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.RolesPermisos
            .Where(x => x.RolId == rolId)
            .ToListAsync(cancellationToken);

        dbContext.RolesPermisos.RemoveRange(existing);

        foreach (var permisoId in permisoIds)
        {
            dbContext.RolesPermisos.Add(new EntityRolPermiso
            {
                Id = Guid.NewGuid(),
                RolId = rolId,
                PermisoId = permisoId
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainRolPermiso MapToDomain(EntityRolPermiso x) => new()
    {
        Id = x.Id,
        RolId = x.RolId,
        PermisoId = x.PermisoId
    };

    private static EntityRolPermiso MapToEntity(DomainRolPermiso x) => new()
    {
        Id = x.Id,
        RolId = x.RolId,
        PermisoId = x.PermisoId
    };
}
