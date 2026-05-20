using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente.HistorialUsoAmbiente;
using EntityHistorial = edificio_digital.Entity.Model.HistorialUsoAmbiente;

namespace edificio_digital.Entity.Reservas.HistorialUsoAmbiente;

public class PostgreSqlHistorialUsoAmbienteRepository(AppDbContext dbContext)
    : IHistorialUsoAmbienteRepository, IHistorialUsoAmbienteQueryRepository, IHistorialUsoAmbienteCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        Guid? reservaId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialUsoAmbientes.AsNoTracking();

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (usuarioId.HasValue)
            query = query.Where(x => x.UsuarioId == usuarioId.Value);

        if (reservaId.HasValue)
            query = query.Where(x => x.ReservaId == reservaId.Value);

        if (soloUsosAbiertos)
            query = query.Where(x => x.Fin == null);

        return await query
            .OrderByDescending(x => x.Inicio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainHistorial?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.HistorialUsoAmbientes
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExisteUsoAbiertoPorAmbienteAsync(
        Guid ambienteId,
        Guid? excludeRegistroId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialUsoAmbientes.AsNoTracking()
            .Where(x => x.AmbienteId == ambienteId && x.Fin == null);

        if (excludeRegistroId.HasValue)
            query = query.Where(x => x.Id != excludeRegistroId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialUsoAmbientes.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task CerrarUsoAsync(
        Guid registroId,
        DateTime fin,
        string? observacion,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.HistorialUsoAmbientes.FirstOrDefaultAsync(x => x.Id == registroId, cancellationToken)
            ?? throw new InvalidOperationException("Registro de uso de ambiente no encontrado.");

        entity.Fin = fin;
        entity.Observacion = observacion;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        UsuarioId = x.UsuarioId,
        ReservaId = x.ReservaId,
        Inicio = x.Inicio,
        Fin = x.Fin,
        TipoUso = x.TipoUso,
        Observacion = x.Observacion
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        AmbienteId = x.AmbienteId,
        UsuarioId = x.UsuarioId,
        ReservaId = x.ReservaId,
        Inicio = x.Inicio,
        Fin = x.Fin,
        TipoUso = x.TipoUso,
        Observacion = x.Observacion
    };
}
