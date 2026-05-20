using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo.HistorialUsoEquipo;
using EntityHistorial = edificio_digital.Entity.Model.HistorialUsoEquipo;

namespace edificio_digital.Entity.Recursos.HistorialUsoEquipo;

public class PostgreSqlHistorialUsoEquipoRepository(AppDbContext dbContext)
    : IHistorialUsoEquipoRepository, IHistorialUsoEquipoQueryRepository, IHistorialUsoEquipoCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        Guid? equipoId = null,
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialUsoEquipos.AsNoTracking();

        if (equipoId.HasValue)
            query = query.Where(x => x.EquipoId == equipoId.Value);

        if (ambienteId.HasValue)
            query = query.Where(x => x.AmbienteId == ambienteId.Value);

        if (usuarioId.HasValue)
            query = query.Where(x => x.UsuarioId == usuarioId.Value);

        if (soloUsosAbiertos)
            query = query.Where(x => x.Fin == null);

        return await query
            .OrderByDescending(x => x.Inicio)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainHistorial?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.HistorialUsoEquipos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExisteUsoAbiertoPorEquipoAsync(
        Guid equipoId,
        Guid? excludeRegistroId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialUsoEquipos.AsNoTracking()
            .Where(x => x.EquipoId == equipoId && x.Fin == null);

        if (excludeRegistroId.HasValue)
            query = query.Where(x => x.Id != excludeRegistroId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialUsoEquipos.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task CerrarUsoAsync(
        Guid registroId,
        DateTime fin,
        string? motivo,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.HistorialUsoEquipos.FirstOrDefaultAsync(x => x.Id == registroId, cancellationToken)
            ?? throw new InvalidOperationException("Registro de uso no encontrado.");

        entity.Fin = fin;
        entity.Motivo = motivo;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        EquipoId = x.EquipoId,
        AmbienteId = x.AmbienteId,
        UsuarioId = x.UsuarioId,
        Inicio = x.Inicio,
        Fin = x.Fin,
        Motivo = x.Motivo
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        EquipoId = x.EquipoId,
        AmbienteId = x.AmbienteId,
        UsuarioId = x.UsuarioId,
        Inicio = x.Inicio,
        Fin = x.Fin,
        Motivo = x.Motivo
    };
}
