using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Seguridad.Roles;
using Microsoft.EntityFrameworkCore;
using DomainRol = edificio_digital.Models.Domain.Seguridad.Roles.Rol;
using EntityRol = edificio_digital.Entity.Model.Usuario.Rol;

namespace edificio_digital.Entity.Seguridad.Roles;

// Persistencia PostgreSQL del catálogo de roles (usuario.roles).
public class PostgreSqlRolRepository(AppDbContext dbContext)
    : IRolRepository, IRolQueryRepository, IRolCommandRepository
{
    public async Task<IReadOnlyList<DomainRol>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Roles
            .AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);

    public async Task<DomainRol?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DomainRol?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeRolId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Roles.AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized);

        if (excludeRolId.HasValue)
            query = query.Where(x => x.Id != excludeRolId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainRol rol, CancellationToken cancellationToken = default)
    {
        dbContext.Roles.Add(MapToEntity(rol));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainRol rol, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Roles.FirstOrDefaultAsync(x => x.Id == rol.Id, cancellationToken)
            ?? throw new InvalidOperationException("Rol no encontrado.");

        entity.Codigo = rol.Codigo;
        entity.Nombre = rol.Nombre;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainRol MapToDomain(EntityRol x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre
    };

    private static EntityRol MapToEntity(DomainRol x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre
    };
}
