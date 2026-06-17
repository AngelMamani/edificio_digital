using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.TiposAmbiente;
using Microsoft.EntityFrameworkCore;
using DomainTipo = edificio_digital.Models.Domain.Estructura.TiposAmbiente.TipoAmbiente;
using EntityTipo = edificio_digital.Entity.Model.TipoAmbiente;

namespace edificio_digital.Entity.Estructura.TiposAmbiente;

public class PostgreSqlTipoAmbienteRepository(AppDbContext dbContext)
    : ITipoAmbienteRepository, ITipoAmbienteQueryRepository, ITipoAmbienteCommandRepository
{
    public async Task<IReadOnlyList<DomainTipo>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.TiposAmbiente
            .AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);

    public async Task<DomainTipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.TiposAmbiente
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DomainTipo?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        return await dbContext.TiposAmbiente
            .AsNoTracking()
            .Where(x => x.Codigo.ToUpper() == normalized)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.TiposAmbiente.AsNoTracking()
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
        var query = dbContext.TiposAmbiente.AsNoTracking()
            .Where(x => x.Nombre.ToUpper() == normalized);

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> TieneAmbientesConCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        return dbContext.Ambientes.AsNoTracking()
            .AnyAsync(x => x.Tipo.ToUpper() == normalized, cancellationToken);
    }

    public async Task AddAsync(DomainTipo tipo, CancellationToken cancellationToken = default)
    {
        dbContext.TiposAmbiente.Add(MapToEntity(tipo));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainTipo tipo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.TiposAmbiente.FirstOrDefaultAsync(x => x.Id == tipo.Id, cancellationToken)
            ?? throw new InvalidOperationException("Tipo de ambiente no encontrado.");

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
        var entity = await dbContext.TiposAmbiente.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Tipo de ambiente no encontrado.");

        dbContext.TiposAmbiente.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new TipoAmbienteConReferenciasException(innerException: ex);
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
