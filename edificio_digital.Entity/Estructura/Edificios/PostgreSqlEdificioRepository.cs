using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.Edificios;
using Microsoft.EntityFrameworkCore;
using DomainEdificio = edificio_digital.Models.Domain.Estructura.Edificios.Edificio;
using EntityEdificio = edificio_digital.Entity.Model.Edificio;

namespace edificio_digital.Entity.Estructura.Edificios;

// Persistencia PostgreSQL del módulo Edificios.
public class PostgreSqlEdificioRepository(AppDbContext dbContext)
    : IEdificioRepository, IEdificioQueryRepository, IEdificioCommandRepository
{
    // Lista edificios; filtro opcional por sede y por activos.
    public async Task<IReadOnlyList<DomainEdificio>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Edificios.AsNoTracking();

        if (sedeId.HasValue)
            query = query.Where(x => x.SedeId == sedeId.Value);

        if (soloActivos)
            query = query.Where(x => x.Activo);

        return await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    // Detalle por id.
    public async Task<DomainEdificio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Edificios
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    // Unicidad de código dentro de la misma sede.
    public async Task<bool> ExistsByCodigoEnSedeAsync(
        Guid sedeId,
        string codigo,
        Guid? excludeEdificioId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Edificios.AsNoTracking()
            .Where(x => x.SedeId == sedeId && x.Codigo.ToUpper() == normalized);

        if (excludeEdificioId.HasValue)
            query = query.Where(x => x.Id != excludeEdificioId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    // Alta en estructura.edificios.
    public async Task AddAsync(DomainEdificio edificio, CancellationToken cancellationToken = default)
    {
        dbContext.Edificios.Add(MapToEntity(edificio));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualización completa del edificio.
    public async Task UpdateAsync(DomainEdificio edificio, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Edificios.FirstOrDefaultAsync(x => x.Id == edificio.Id, cancellationToken)
            ?? throw new InvalidOperationException("Edificio no encontrado.");

        entity.SedeId = edificio.SedeId;
        entity.Codigo = edificio.Codigo;
        entity.Nombre = edificio.Nombre;
        entity.Activo = edificio.Activo;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Activa o desactiva el edificio.
    public async Task SetActivoAsync(Guid edificioId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Edificios.FirstOrDefaultAsync(x => x.Id == edificioId, cancellationToken)
            ?? throw new InvalidOperationException("Edificio no encontrado.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainEdificio MapToDomain(EntityEdificio x) => new()
    {
        Id = x.Id,
        SedeId = x.SedeId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Activo = x.Activo
    };

    private static EntityEdificio MapToEntity(DomainEdificio x) => new()
    {
        Id = x.Id,
        SedeId = x.SedeId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Activo = x.Activo
    };
}
