using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.TiposEquipo;
using Microsoft.EntityFrameworkCore;
using DomainTipo = edificio_digital.Models.Domain.Estructura.TiposEquipo.TipoEquipo;
using EntityTipo = edificio_digital.Entity.Model.TipoEquipo;

namespace edificio_digital.Entity.Estructura.TiposEquipo;

public class PostgreSqlTipoEquipoRepository(AppDbContext dbContext)
    : ITipoEquipoRepository, ITipoEquipoQueryRepository, ITipoEquipoCommandRepository
{
    public async Task<IReadOnlyList<DomainTipo>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.TiposEquipo
            .AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);

    public async Task<DomainTipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.TiposEquipo
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.TiposEquipo.AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized);

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNombreAsync(
        string nombre,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = DomainTipo.NormalizarNombreComparacion(nombre);
        var query = dbContext.TiposEquipo.AsNoTracking()
            .Where(x => x.Nombre.ToUpper() == normalized);

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> TieneAmbientesConTipoAsync(Guid tipoEquipoId, CancellationToken cancellationToken = default) =>
        dbContext.AmbienteEquipamiento.AsNoTracking()
            .AnyAsync(x => x.TipoEquipoId == tipoEquipoId, cancellationToken);

    public async Task AddAsync(DomainTipo tipo, CancellationToken cancellationToken = default)
    {
        dbContext.TiposEquipo.Add(MapToEntity(tipo));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainTipo tipo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.TiposEquipo.FirstOrDefaultAsync(x => x.Id == tipo.Id, cancellationToken)
            ?? throw new InvalidOperationException("Tipo de equipo no encontrado.");

        entity.Codigo = tipo.Codigo;
        entity.Nombre = tipo.Nombre;
        entity.CreadoEn = tipo.CreadoEn;
        entity.CreadoPorUsuarioId = tipo.CreadoPorUsuarioId;
        entity.ModificadoEn = tipo.ModificadoEn;
        entity.ModificadoPorUsuarioId = tipo.ModificadoPorUsuarioId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.TiposEquipo.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Tipo de equipo no encontrado.");

        dbContext.TiposEquipo.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new TipoEquipoConReferenciasException(innerException: ex);
        }
    }

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }

    private static DomainTipo MapToDomain(EntityTipo x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    private static EntityTipo MapToEntity(DomainTipo x) => new()
    {
        Id = x.Id,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };
}
