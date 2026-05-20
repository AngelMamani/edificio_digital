using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;
using Microsoft.EntityFrameworkCore;
using DomainCalendario = edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia.ReservaCalendarioDia;
using EntityCalendario = edificio_digital.Entity.Model.ReservaCalendarioDia;

namespace edificio_digital.Entity.Reservas.ReservasCalendarioDia;

public class PostgreSqlReservaCalendarioDiaRepository(AppDbContext dbContext)
    : IReservaCalendarioDiaRepository, IReservaCalendarioDiaQueryRepository, IReservaCalendarioDiaCommandRepository
{
    public async Task<IReadOnlyList<DomainCalendario>> ListAsync(
        Guid? reservaId = null,
        Guid? ambienteId = null,
        DateOnly? fecha = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.ReservasCalendarioDia.AsNoTracking();

        if (reservaId.HasValue)
            query = query.Where(x => x.ReservaId == reservaId.Value);

        if (ambienteId.HasValue)
            query = query.Where(x => x.Reserva.AmbienteId == ambienteId.Value);

        if (fecha.HasValue)
            query = query.Where(x => x.Fecha == fecha.Value);

        return await query
            .OrderBy(x => x.Fecha)
            .ThenBy(x => x.HoraInicio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainCalendario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.ReservasCalendarioDia
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainCalendario dia, CancellationToken cancellationToken = default)
    {
        dbContext.ReservasCalendarioDia.Add(MapToEntity(dia));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainCalendario dia, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ReservasCalendarioDia.FirstOrDefaultAsync(x => x.Id == dia.Id, cancellationToken)
            ?? throw new InvalidOperationException("Día de calendario no encontrado.");

        entity.ReservaId = dia.ReservaId;
        entity.Fecha = dia.Fecha;
        entity.HoraInicio = dia.HoraInicio;
        entity.HoraFin = dia.HoraFin;
        entity.Estado = dia.Estado;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetEstadoAsync(Guid calendarioDiaId, string estado, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ReservasCalendarioDia.FirstOrDefaultAsync(x => x.Id == calendarioDiaId, cancellationToken)
            ?? throw new InvalidOperationException("Día de calendario no encontrado.");

        entity.Estado = estado;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainCalendario MapToDomain(EntityCalendario x) => new()
    {
        Id = x.Id,
        ReservaId = x.ReservaId,
        Fecha = x.Fecha,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin,
        Estado = x.Estado
    };

    private static EntityCalendario MapToEntity(DomainCalendario x) => new()
    {
        Id = x.Id,
        ReservaId = x.ReservaId,
        Fecha = x.Fecha,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin,
        Estado = x.Estado
    };
}
