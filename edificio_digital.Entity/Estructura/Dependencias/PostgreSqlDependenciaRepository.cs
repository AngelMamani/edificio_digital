using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using Microsoft.EntityFrameworkCore;
using DomainDependencia = edificio_digital.Models.Domain.Estructura.Dependencias.Dependencia;
using EntityDependencia = edificio_digital.Entity.Model.Dependencia;

namespace edificio_digital.Entity.Estructura.Dependencias;

// Persistencia PostgreSQL del módulo Dependencias (RF05).
public class PostgreSqlDependenciaRepository(AppDbContext dbContext)
    : IDependenciaRepository, IDependenciaQueryRepository, IDependenciaCommandRepository
{
    // Lista dependencias; filtro por sede y/o solo activas.
    public async Task<IReadOnlyList<DomainDependencia>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Dependencias.AsNoTracking();

        if (sedeId.HasValue)
            query = query.Where(x => x.SedeId == sedeId.Value);

        if (soloActivas)
            query = query.Where(x => x.Activo);

        return await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    // Detalle por id.
    public async Task<DomainDependencia?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Dependencias
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    // Unicidad de código dentro de la sede.
    public async Task<bool> ExistsByCodigoEnSedeAsync(
        Guid sedeId,
        string codigo,
        Guid? excludeDependenciaId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Dependencias.AsNoTracking()
            .Where(x => x.SedeId == sedeId && x.Codigo.ToUpper() == normalized);

        if (excludeDependenciaId.HasValue)
            query = query.Where(x => x.Id != excludeDependenciaId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> TieneAmbientesEnDependenciaAsync(Guid dependenciaId, CancellationToken cancellationToken = default) =>
        dbContext.Ambientes.AsNoTracking().AnyAsync(x => x.DependenciaId == dependenciaId, cancellationToken);

    public async Task<HashSet<Guid>> GetDependenciaIdsConAmbientesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Ambientes.AsNoTracking()
            .Select(x => x.DependenciaId)
            .Distinct()
            .ToHashSetAsync(cancellationToken);

    // Alta en estructura.dependencias.
    public async Task AddAsync(DomainDependencia dependencia, CancellationToken cancellationToken = default)
    {
        dbContext.Dependencias.Add(MapToEntity(dependencia));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualización de la dependencia.
    public async Task UpdateAsync(DomainDependencia dependencia, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Dependencias.FirstOrDefaultAsync(x => x.Id == dependencia.Id, cancellationToken)
            ?? throw new InvalidOperationException("Dependencia no encontrada.");

        entity.SedeId = dependencia.SedeId;
        entity.Codigo = dependencia.Codigo;
        entity.Nombre = dependencia.Nombre;
        entity.Tipo = dependencia.Tipo;
        entity.Activo = dependencia.Activo;
        entity.CreadoEn = dependencia.CreadoEn;
        entity.CreadoPorUsuarioId = dependencia.CreadoPorUsuarioId;
        entity.ModificadoEn = dependencia.ModificadoEn;
        entity.ModificadoPorUsuarioId = dependencia.ModificadoPorUsuarioId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Activa o desactiva la dependencia.
    public async Task SetActivoAsync(Guid dependenciaId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Dependencias.FirstOrDefaultAsync(x => x.Id == dependenciaId, cancellationToken)
            ?? throw new InvalidOperationException("Dependencia no encontrada.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid dependenciaId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Dependencias.FirstOrDefaultAsync(x => x.Id == dependenciaId, cancellationToken)
            ?? throw new InvalidOperationException("Dependencia no encontrada.");

        dbContext.Dependencias.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new DependenciaConReferenciasException(innerException: ex);
        }
    }

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }

    private static DomainDependencia MapToDomain(EntityDependencia x) => new()
    {
        Id = x.Id,
        SedeId = x.SedeId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    private static EntityDependencia MapToEntity(DomainDependencia x) => new()
    {
        Id = x.Id,
        SedeId = x.SedeId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };
}
