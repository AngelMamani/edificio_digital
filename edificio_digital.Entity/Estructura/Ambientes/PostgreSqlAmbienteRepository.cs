using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using Microsoft.EntityFrameworkCore;
using DomainAmbiente = edificio_digital.Models.Domain.Estructura.Ambientes.Ambiente;
using EntityAmbiente = edificio_digital.Entity.Model.Ambiente;

namespace edificio_digital.Entity.Estructura.Ambientes;

// Persistencia PostgreSQL del módulo Ambientes.
public class PostgreSqlAmbienteRepository(AppDbContext dbContext)
    : IAmbienteRepository, IAmbienteQueryRepository, IAmbienteCommandRepository
{
    // Lista ambientes; filtros por piso, dependencia y/o solo publicables.
    public async Task<IReadOnlyList<DomainAmbiente>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Ambientes.AsNoTracking();

        if (pisoId.HasValue)
            query = query.Where(x => x.PisoId == pisoId.Value);

        if (dependenciaId.HasValue)
            query = query.Where(x => x.DependenciaId == dependenciaId.Value);

        if (soloPublicables)
            query = query.Where(x => x.Publicable);

        return await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    // Detalle por id.
    public async Task<DomainAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Ambientes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    // Unicidad de código dentro del piso.
    public async Task<bool> ExistsByCodigoEnPisoAsync(
        Guid pisoId,
        string codigo,
        Guid? excludeAmbienteId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        var query = dbContext.Ambientes.AsNoTracking()
            .Where(x => x.PisoId == pisoId && x.Codigo.ToUpper() == normalized);

        if (excludeAmbienteId.HasValue)
            query = query.Where(x => x.Id != excludeAmbienteId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> TieneReservasEnAmbienteAsync(Guid ambienteId, CancellationToken cancellationToken = default) =>
        dbContext.Reservas.AsNoTracking().AnyAsync(x => x.AmbienteId == ambienteId, cancellationToken);

    public async Task<HashSet<Guid>> GetAmbienteIdsConReservasAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Reservas.AsNoTracking()
            .Select(x => x.AmbienteId)
            .Distinct()
            .ToHashSetAsync(cancellationToken);

    // Alta en estructura.ambientes.
    public async Task AddAsync(DomainAmbiente ambiente, CancellationToken cancellationToken = default)
    {
        dbContext.Ambientes.Add(MapToEntity(ambiente));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualización completa del ambiente.
    public async Task UpdateAsync(DomainAmbiente ambiente, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Ambientes.FirstOrDefaultAsync(x => x.Id == ambiente.Id, cancellationToken)
            ?? throw new InvalidOperationException("Ambiente no encontrado.");

        entity.PisoId = ambiente.PisoId;
        entity.DependenciaId = ambiente.DependenciaId;
        entity.Codigo = ambiente.Codigo;
        entity.Nombre = ambiente.Nombre;
        entity.Tipo = ambiente.Tipo;
        entity.AforoMaximo = ambiente.AforoMaximo;
        entity.Estado = ambiente.Estado;
        entity.Publicable = ambiente.Publicable;
        entity.Observacion = ambiente.Observacion;
        entity.CreadoEn = ambiente.CreadoEn;
        entity.CreadoPorUsuarioId = ambiente.CreadoPorUsuarioId;
        entity.ModificadoEn = ambiente.ModificadoEn;
        entity.ModificadoPorUsuarioId = ambiente.ModificadoPorUsuarioId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Cambia solo la columna estado (ACTIVO, BLOQUEADO, INACTIVO).
    public async Task SetEstadoAsync(Guid ambienteId, string estado, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Ambientes.FirstOrDefaultAsync(x => x.Id == ambienteId, cancellationToken)
            ?? throw new InvalidOperationException("Ambiente no encontrado.");

        entity.Estado = estado;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid ambienteId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Ambientes.FirstOrDefaultAsync(x => x.Id == ambienteId, cancellationToken)
            ?? throw new InvalidOperationException("Ambiente no encontrado.");

        dbContext.Ambientes.Remove(entity);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new AmbienteConReferenciasException(innerException: ex);
        }
    }

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }

    private static DomainAmbiente MapToDomain(EntityAmbiente x) => new()
    {
        Id = x.Id,
        PisoId = x.PisoId,
        DependenciaId = x.DependenciaId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        AforoMaximo = x.AforoMaximo,
        Estado = x.Estado,
        Publicable = x.Publicable,
        Observacion = x.Observacion,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };

    private static EntityAmbiente MapToEntity(DomainAmbiente x) => new()
    {
        Id = x.Id,
        PisoId = x.PisoId,
        DependenciaId = x.DependenciaId,
        Codigo = x.Codigo,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        AforoMaximo = x.AforoMaximo,
        Estado = x.Estado,
        Publicable = x.Publicable,
        Observacion = x.Observacion,
        CreadoEn = x.CreadoEn,
        CreadoPorUsuarioId = x.CreadoPorUsuarioId,
        ModificadoEn = x.ModificadoEn,
        ModificadoPorUsuarioId = x.ModificadoPorUsuarioId
    };
}
