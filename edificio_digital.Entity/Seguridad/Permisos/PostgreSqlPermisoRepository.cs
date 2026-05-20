using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Seguridad.Permisos;
using Microsoft.EntityFrameworkCore;
using DomainPermiso = edificio_digital.Models.Domain.Seguridad.Permisos.Permiso;
using EntityPermiso = edificio_digital.Entity.Model.Permiso;

namespace edificio_digital.Entity.Seguridad.Permisos;

// Persistencia PostgreSQL del catálogo de permisos (seguridad.permisos).
public class PostgreSqlPermisoRepository(AppDbContext dbContext)
    : IPermisoRepository, IPermisoQueryRepository, IPermisoCommandRepository
{
    public async Task<IReadOnlyList<DomainPermiso>> ListAsync(
        string? recurso = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Permisos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(recurso))
            query = query.Where(x => x.Recurso == recurso);

        return await query
            .OrderBy(x => x.Recurso)
            .ThenBy(x => x.Accion)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainPermiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Permisos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludePermisoId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Permisos.AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized);

        if (excludePermisoId.HasValue)
            query = query.Where(x => x.Id != excludePermisoId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainPermiso permiso, CancellationToken cancellationToken = default)
    {
        dbContext.Permisos.Add(MapToEntity(permiso));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainPermiso permiso, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Permisos.FirstOrDefaultAsync(x => x.Id == permiso.Id, cancellationToken)
            ?? throw new InvalidOperationException("Permiso no encontrado.");

        entity.Codigo = permiso.Codigo;
        entity.Recurso = permiso.Recurso;
        entity.Accion = permiso.Accion;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainPermiso MapToDomain(EntityPermiso x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Recurso = x.Recurso,
        Accion = x.Accion
    };

    private static EntityPermiso MapToEntity(DomainPermiso x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Recurso = x.Recurso,
        Accion = x.Accion
    };
}
