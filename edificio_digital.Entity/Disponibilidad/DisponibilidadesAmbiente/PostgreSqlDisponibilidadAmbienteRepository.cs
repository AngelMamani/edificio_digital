using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;
using Microsoft.EntityFrameworkCore;
using DomainDisponibilidad = edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente.DisponibilidadAmbiente;
using EntityDisponibilidad = edificio_digital.Entity.Model.DisponibilidadAmbiente;

namespace edificio_digital.Entity.Disponibilidad.DisponibilidadesAmbiente;

public class PostgreSqlDisponibilidadAmbienteRepository(AppDbContext dbContext)
    : IDisponibilidadAmbienteRepository, IDisponibilidadAmbienteQueryRepository, IDisponibilidadAmbienteCommandRepository
{
    public async Task<IReadOnlyList<DomainDisponibilidad>> ListAsync(
        Guid? ambienteId = null,
        Guid? franjaHorariaId = null,
        bool soloDisponibles = false,
        DateOnly? vigenteEn = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.DisponibilidadesAmbiente.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (franjaHorariaId.HasValue)
            query = query.Where(x => x.FranjaHorariaId == franjaHorariaId.Value);

        if (soloDisponibles)
            query = query.Where(x => x.Disponible);

        if (vigenteEn.HasValue)
        {
            var fecha = vigenteEn.Value;
            query = query.Where(x =>
                x.VigenciaDesde <= fecha
                && (x.VigenciaHasta == null || x.VigenciaHasta >= fecha));
        }

        return await query
            .OrderBy(x => x.VigenciaDesde)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainDisponibilidad?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.DisponibilidadesAmbiente
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainDisponibilidad disponibilidad, CancellationToken cancellationToken = default)
    {
        dbContext.DisponibilidadesAmbiente.Add(MapToEntity(disponibilidad));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainDisponibilidad disponibilidad, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.DisponibilidadesAmbiente.FirstOrDefaultAsync(x => x.Id == disponibilidad.Id, cancellationToken)
            ?? throw new InvalidOperationException("Disponibilidad no encontrada.");

        entity.AmbienteId = disponibilidad.AmbienteId;
        entity.FranjaHorariaId = disponibilidad.FranjaHorariaId;
        entity.VigenciaDesde = disponibilidad.VigenciaDesde;
        entity.VigenciaHasta = disponibilidad.VigenciaHasta;
        entity.Disponible = disponibilidad.Disponible;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetDisponibleAsync(Guid disponibilidadId, bool disponible, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.DisponibilidadesAmbiente.FirstOrDefaultAsync(x => x.Id == disponibilidadId, cancellationToken)
            ?? throw new InvalidOperationException("Disponibilidad no encontrada.");

        entity.Disponible = disponible;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainDisponibilidad MapToDomain(EntityDisponibilidad x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        FranjaHorariaId = x.FranjaHorariaId,
        VigenciaDesde = x.VigenciaDesde,
        VigenciaHasta = x.VigenciaHasta,
        Disponible = x.Disponible
    };

    private static EntityDisponibilidad MapToEntity(DomainDisponibilidad x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        FranjaHorariaId = x.FranjaHorariaId,
        VigenciaDesde = x.VigenciaDesde,
        VigenciaHasta = x.VigenciaHasta,
        Disponible = x.Disponible
    };
}
