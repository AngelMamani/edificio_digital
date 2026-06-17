using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.Sedes;
using Microsoft.EntityFrameworkCore;
using DomainSede = edificio_digital.Models.Domain.Estructura.Sedes.Sede;
using EntitySede = edificio_digital.Entity.Model.Sede;

namespace edificio_digital.Entity.Estructura.Sedes;

// Persistencia PostgreSQL del módulo Sedes (implementa los 3 puertos del dominio).
public class PostgreSqlSedeRepository(AppDbContext dbContext)
    : ISedeRepository, ISedeQueryRepository, ISedeCommandRepository
{
    // Lee tabla sedes; opcional solo activas; devuelve entidades de dominio.
    public async Task<IReadOnlyList<DomainSede>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Sedes.AsNoTracking();

        if (soloActivas)
            query = query.Where(x => x.Activo);

        return await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    // Busca una sede por id (sin seguimiento EF).
    public async Task<DomainSede?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Sedes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    // Comprueba si ya existe el código (ignora mayúsculas; puede excluir un id en edición).
    public async Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeSedeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Sedes.AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized);

        if (excludeSedeId.HasValue)
            query = query.Where(x => x.Id != excludeSedeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    // Inserta fila nueva en estructura.sedes.
    public async Task AddAsync(DomainSede sede, CancellationToken cancellationToken = default)
    {
        dbContext.Sedes.Add(MapToEntity(sede));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualiza campos de una sede existente (entidad rastreada).
    public async Task UpdateAsync(DomainSede sede, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Sedes.FirstOrDefaultAsync(x => x.Id == sede.Id, cancellationToken)
            ?? throw new InvalidOperationException("Sede no encontrada.");

        entity.Codigo = sede.Codigo;
        entity.Nombre = sede.Nombre;
        entity.Direccion = sede.Direccion;
        entity.Activo = sede.Activo;
        entity.CreadoEn = sede.CreadoEn;
        entity.CreadoPorUsuarioId = sede.CreadoPorUsuarioId;
        entity.ModificadoEn = sede.ModificadoEn;
        entity.ModificadoPorUsuarioId = sede.ModificadoPorUsuarioId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Cambia solo la columna activo (baja lógica).
    public async Task SetActivoAsync(Guid sedeId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Sedes.FirstOrDefaultAsync(x => x.Id == sedeId, cancellationToken)
            ?? throw new InvalidOperationException("Sede no encontrada.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Elimina la fila de estructura.sedes (borrado físico).
    public async Task DeleteAsync(Guid sedeId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Sedes.FirstOrDefaultAsync(x => x.Id == sedeId, cancellationToken)
            ?? throw new InvalidOperationException("Sede no encontrada.");

        dbContext.Sedes.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new SedeConReferenciasException(innerException: ex);
        }
    }

    // Convierte fila EF a entidad de dominio.
    private static DomainSede MapToDomain(EntitySede x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Direccion = x.Direccion,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    // Convierte entidad de dominio a fila EF para insertar.
    private static EntitySede MapToEntity(DomainSede x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Direccion = x.Direccion,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }
}
