using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using Microsoft.EntityFrameworkCore;
using DomainFranja = edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias.FranjaHoraria;
using EntityFranja = edificio_digital.Entity.Model.FranjaHoraria;

namespace edificio_digital.Entity.Disponibilidad.FranjasHorarias;

public class PostgreSqlFranjaHorariaRepository(AppDbContext dbContext)
    : IFranjaHorariaRepository, IFranjaHorariaQueryRepository, IFranjaHorariaCommandRepository
{
    public async Task<IReadOnlyList<DomainFranja>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.FranjasHorarias.AsNoTracking();

        if (diaSemana.HasValue)
            query = query.Where(x => x.DiaSemana == diaSemana.Value);

        return await query
            .OrderBy(x => x.DiaSemana)
            .ThenBy(x => x.HoraInicio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainFranja?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.FranjasHorarias
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsByDiaYHorarioAsync(
        int diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFin,
        Guid? excludeFranjaId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.FranjasHorarias.AsNoTracking()
            .Where(x => x.DiaSemana == diaSemana && x.HoraInicio == horaInicio && x.HoraFin == horaFin);

        if (excludeFranjaId.HasValue)
            query = query.Where(x => x.Id != excludeFranjaId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainFranja franja, CancellationToken cancellationToken = default)
    {
        dbContext.FranjasHorarias.Add(MapToEntity(franja));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainFranja franja, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.FranjasHorarias.FirstOrDefaultAsync(x => x.Id == franja.Id, cancellationToken)
            ?? throw new InvalidOperationException("Franja horaria no encontrada.");

        entity.DiaSemana = franja.DiaSemana;
        entity.HoraInicio = franja.HoraInicio;
        entity.HoraFin = franja.HoraFin;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.FranjasHorarias.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Franja horaria no encontrada.");

        dbContext.FranjasHorarias.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> TieneDisponibilidadesVinculadasAsync(
        Guid franjaHorariaId,
        CancellationToken cancellationToken = default) =>
        dbContext.DisponibilidadesAmbiente.AsNoTracking()
            .AnyAsync(d => d.FranjaHorariaId == franjaHorariaId, cancellationToken);

    private static DomainFranja MapToDomain(EntityFranja x) => new()
    {
        Id = x.Id,
        DiaSemana = x.DiaSemana,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin
    };

    private static EntityFranja MapToEntity(DomainFranja x) => new()
    {
        Id = x.Id,
        DiaSemana = x.DiaSemana,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin
    };
}
