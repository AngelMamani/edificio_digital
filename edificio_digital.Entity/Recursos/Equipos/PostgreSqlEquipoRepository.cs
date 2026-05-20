using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Recursos.Equipos;
using Microsoft.EntityFrameworkCore;
using DomainEquipo = edificio_digital.Models.Domain.Recursos.Equipos.Equipo;
using EntityEquipo = edificio_digital.Entity.Model.Equipo;

namespace edificio_digital.Entity.Recursos.Equipos;

public class PostgreSqlEquipoRepository(AppDbContext dbContext)
    : IEquipoRepository, IEquipoQueryRepository, IEquipoCommandRepository
{
    public async Task<IReadOnlyList<DomainEquipo>> ListAsync(
        Guid? ambienteId = null,
        Guid? dependenciaId = null,
        bool soloOperativos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Equipos.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (dependenciaId.HasValue)
            query = query.Where(x => x.DependenciaId == dependenciaId.Value);

        if (soloOperativos)
            query = query.Where(x => x.Estado == EquipoEstados.Operativo);

        return await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainEquipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Equipos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsByCodigoPatrimonialAsync(
        string codigoPatrimonial,
        Guid? excludeEquipoId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigoPatrimonial.Trim().ToUpperInvariant();
        var query = dbContext.Equipos.AsNoTracking()
            .Where(x => x.CodigoPatrimonial.ToUpper() == normalized);

        if (excludeEquipoId.HasValue)
            query = query.Where(x => x.Id != excludeEquipoId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainEquipo equipo, CancellationToken cancellationToken = default)
    {
        dbContext.Equipos.Add(MapToEntity(equipo));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainEquipo equipo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Equipos.FirstOrDefaultAsync(x => x.Id == equipo.Id, cancellationToken)
            ?? throw new InvalidOperationException("Equipo no encontrado.");

        entity.AmbienteId = equipo.AmbienteId;
        entity.DependenciaId = equipo.DependenciaId;
        entity.CodigoPatrimonial = equipo.CodigoPatrimonial;
        entity.Serie = equipo.Serie;
        entity.Nombre = equipo.Nombre;
        entity.Tipo = equipo.Tipo;
        entity.Estado = equipo.Estado;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetEstadoAsync(Guid equipoId, string estado, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Equipos.FirstOrDefaultAsync(x => x.Id == equipoId, cancellationToken)
            ?? throw new InvalidOperationException("Equipo no encontrado.");

        entity.Estado = estado;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainEquipo MapToDomain(EntityEquipo x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        DependenciaId = x.DependenciaId,
        CodigoPatrimonial = x.CodigoPatrimonial,
        Serie = x.Serie,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        Estado = x.Estado
    };

    private static EntityEquipo MapToEntity(DomainEquipo x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        DependenciaId = x.DependenciaId,
        CodigoPatrimonial = x.CodigoPatrimonial,
        Serie = x.Serie,
        Nombre = x.Nombre,
        Tipo = x.Tipo,
        Estado = x.Estado
    };
}
