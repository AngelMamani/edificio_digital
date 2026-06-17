using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Reservas.Reservas;
using Microsoft.EntityFrameworkCore;
using DomainReserva = edificio_digital.Models.Domain.Reservas.Reservas.Reserva;
using EntityReserva = edificio_digital.Entity.Model.Reserva;

namespace edificio_digital.Entity.Reservas.Reservas;

public class PostgreSqlReservaRepository(AppDbContext dbContext)
    : IReservaRepository, IReservaQueryRepository, IReservaCommandRepository
{
    public async Task<IReadOnlyList<DomainReserva>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        Guid? dependenciaAmbienteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Reservas.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (solicitanteId.HasValue)
            query = query.Where(x => x.SolicitanteId == solicitanteId.Value);

        if (dependenciaAmbienteId.HasValue)
        {
            var depId = dependenciaAmbienteId.Value;
            query = query.Where(r =>
                dbContext.Ambientes.Any(a => a.Id == r.AmbienteId && a.DependenciaId == depId));
        }

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(x => x.Estado == estado);

        if (desde.HasValue)
            query = query.Where(x => x.FechaFin >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.FechaInicio <= hasta.Value);

        return await query
            .OrderByDescending(x => x.FechaInicio)
            .ThenByDescending(x => x.HoraInicio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DomainReserva>> ListBloqueantesEnRangoAsync(
        Guid ambienteId,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid? excluirReservaId = null,
        CancellationToken cancellationToken = default)
    {
        var estadosBloqueantes = new[]
        {
            ReservaEstados.Pendiente,
            ReservaEstados.Aprobada,
            ReservaEstados.EnUso
        };

        var query = dbContext.Reservas.AsNoTracking()
            .Where(r => r.AmbienteId == ambienteId
                && estadosBloqueantes.Contains(r.Estado)
                && r.FechaFin >= fechaInicio
                && r.FechaInicio <= fechaFin);

        if (excluirReservaId.HasValue)
            query = query.Where(r => r.Id != excluirReservaId.Value);

        return await query
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainReserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Reservas
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainReserva reserva, CancellationToken cancellationToken = default)
    {
        dbContext.Reservas.Add(MapToEntity(reserva));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainReserva reserva, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Reservas.FirstOrDefaultAsync(x => x.Id == reserva.Id, cancellationToken)
            ?? throw new InvalidOperationException("Reserva no encontrada.");

        entity.AmbienteId = reserva.AmbienteId;
        entity.SolicitanteId = reserva.SolicitanteId;
        entity.DependenciaSolicitanteId = reserva.DependenciaSolicitanteId;
        entity.TipoReserva = reserva.TipoReserva;
        entity.FechaInicio = reserva.FechaInicio;
        entity.FechaFin = reserva.FechaFin;
        entity.HoraInicio = reserva.HoraInicio;
        entity.HoraFin = reserva.HoraFin;
        entity.TipoFranja = reserva.TipoFranja;
        entity.ReglaRecurrencia = reserva.ReglaRecurrencia;
        entity.Estado = reserva.Estado;
        entity.PrioridadAplicada = reserva.PrioridadAplicada;
        entity.Motivo = reserva.Motivo;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetEstadoAsync(Guid reservaId, string estado, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Reservas.FirstOrDefaultAsync(x => x.Id == reservaId, cancellationToken)
            ?? throw new InvalidOperationException("Reserva no encontrada.");

        entity.Estado = estado;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainReserva MapToDomain(EntityReserva x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        SolicitanteId = x.SolicitanteId,
        DependenciaSolicitanteId = x.DependenciaSolicitanteId,
        TipoReserva = x.TipoReserva,
        FechaInicio = x.FechaInicio,
        FechaFin = x.FechaFin,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin,
        TipoFranja = x.TipoFranja,
        ReglaRecurrencia = x.ReglaRecurrencia,
        Estado = x.Estado,
        PrioridadAplicada = x.PrioridadAplicada,
        Motivo = x.Motivo
    };

    private static EntityReserva MapToEntity(DomainReserva x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        SolicitanteId = x.SolicitanteId,
        DependenciaSolicitanteId = x.DependenciaSolicitanteId,
        TipoReserva = x.TipoReserva,
        FechaInicio = x.FechaInicio,
        FechaFin = x.FechaFin,
        HoraInicio = x.HoraInicio,
        HoraFin = x.HoraFin,
        TipoFranja = x.TipoFranja,
        ReglaRecurrencia = x.ReglaRecurrencia,
        Estado = x.Estado,
        PrioridadAplicada = x.PrioridadAplicada,
        Motivo = x.Motivo
    };
}
