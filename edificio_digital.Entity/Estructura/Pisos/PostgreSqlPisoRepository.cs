using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.Pisos;
using Microsoft.EntityFrameworkCore;
using DomainPiso = edificio_digital.Models.Domain.Estructura.Pisos.Piso;
using EntityPiso = edificio_digital.Entity.Model.Piso;

namespace edificio_digital.Entity.Estructura.Pisos;

// Persistencia PostgreSQL del módulo Pisos.
public class PostgreSqlPisoRepository(AppDbContext dbContext)
    : IPisoRepository, IPisoQueryRepository, IPisoCommandRepository
{
    // Lista pisos; filtro por edificio y/o solo activos; orden por número.
    public async Task<IReadOnlyList<DomainPiso>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Pisos.AsNoTracking();

        if (edificioId.HasValue)
            query = query.Where(x => x.EdificioId == edificioId.Value);

        if (soloActivos)
            query = query.Where(x => x.Activo);

        return await query
            .OrderBy(x => x.Numero)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    // Detalle por id.
    public async Task<DomainPiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Pisos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    // Unicidad del número de piso dentro del edificio.
    public async Task<bool> ExistsByNumeroEnEdificioAsync(
        Guid edificioId,
        int numero,
        Guid? excludePisoId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Pisos.AsNoTracking()
            .Where(x => x.EdificioId == edificioId && x.Numero == numero);

        if (excludePisoId.HasValue)
            query = query.Where(x => x.Id != excludePisoId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> TieneAmbientesEnPisoAsync(Guid pisoId, CancellationToken cancellationToken = default) =>
        dbContext.Ambientes.AsNoTracking().AnyAsync(x => x.PisoId == pisoId, cancellationToken);

    public async Task<HashSet<Guid>> GetEdificioIdsConPisosAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Pisos.AsNoTracking()
            .Select(x => x.EdificioId)
            .Distinct()
            .ToHashSetAsync(cancellationToken);

    public async Task<HashSet<Guid>> GetPisoIdsConAmbientesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Ambientes.AsNoTracking()
            .Select(x => x.PisoId)
            .Distinct()
            .ToHashSetAsync(cancellationToken);

    // Alta en estructura.pisos.
    public async Task AddAsync(DomainPiso piso, CancellationToken cancellationToken = default)
    {
        dbContext.Pisos.Add(MapToEntity(piso));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualización del piso.
    public async Task UpdateAsync(DomainPiso piso, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Pisos.FirstOrDefaultAsync(x => x.Id == piso.Id, cancellationToken)
            ?? throw new InvalidOperationException("Piso no encontrado.");

        entity.EdificioId = piso.EdificioId;
        entity.Numero = piso.Numero;
        entity.Nombre = piso.Nombre;
        entity.Activo = piso.Activo;
        entity.CreadoEn = piso.CreadoEn;
        entity.CreadoPorUsuarioId = piso.CreadoPorUsuarioId;
        entity.ModificadoEn = piso.ModificadoEn;
        entity.ModificadoPorUsuarioId = piso.ModificadoPorUsuarioId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Activa o desactiva el piso.
    public async Task SetActivoAsync(Guid pisoId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Pisos.FirstOrDefaultAsync(x => x.Id == pisoId, cancellationToken)
            ?? throw new InvalidOperationException("Piso no encontrado.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAllByEdificioAsync(Guid edificioId, CancellationToken cancellationToken = default)
    {
        var pisos = await dbContext.Pisos.Where(x => x.EdificioId == edificioId).ToListAsync(cancellationToken);
        if (pisos.Count == 0)
            return;

        dbContext.Pisos.RemoveRange(pisos);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid pisoId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Pisos.FirstOrDefaultAsync(x => x.Id == pisoId, cancellationToken)
            ?? throw new InvalidOperationException("Piso no encontrado.");

        dbContext.Pisos.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new PisoConReferenciasException(innerException: ex);
        }
    }

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }

    private static DomainPiso MapToDomain(EntityPiso x) => new()
    {
        Id = x.Id,
        EdificioId = x.EdificioId,
        Numero = x.Numero,
        Nombre = x.Nombre,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    private static EntityPiso MapToEntity(DomainPiso x) => new()
    {
        Id = x.Id,
        EdificioId = x.EdificioId,
        Numero = x.Numero,
        Nombre = x.Nombre,
        Activo = x.Activo,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };
}
