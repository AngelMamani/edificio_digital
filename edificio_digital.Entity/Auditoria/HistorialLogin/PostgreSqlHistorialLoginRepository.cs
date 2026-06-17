using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Auditoria.HistorialLogin;
using Microsoft.EntityFrameworkCore;
using DomainHistorial = edificio_digital.Models.Domain.Auditoria.HistorialLogin.HistorialLogin;
using EntityHistorial = edificio_digital.Entity.Model.HistorialLogin;

namespace edificio_digital.Entity.Auditoria.HistorialLogin;

public class PostgreSqlHistorialLoginRepository(AppDbContext dbContext)
    : IHistorialLoginRepository, IHistorialLoginQueryRepository, IHistorialLoginCommandRepository
{
    public async Task<IReadOnlyList<DomainHistorial>> ListAsync(
        string? usuarioIntentado = null,
        bool? exitoso = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.HistorialLogin.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(usuarioIntentado))
            query = query.Where(x => x.UsuarioIntentado == usuarioIntentado);

        if (exitoso.HasValue)
            query = query.Where(x => x.Exitoso == exitoso.Value);

        if (dependenciaAmbitoId.HasValue)
        {
            var emailsDependencia = dbContext.Usuarios
                .Where(u => u.DependenciaId == dependenciaAmbitoId.Value)
                .Select(u => u.Email.ToLower());

            query = query.Where(x => emailsDependencia.Contains(x.UsuarioIntentado.ToLower()));
        }

        if (desde.HasValue)
            query = query.Where(x => x.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.FechaHora <= hasta.Value);

        return await query
            .OrderByDescending(x => x.FechaHora)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainHistorial?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.HistorialLogin
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DomainHistorial registro, CancellationToken cancellationToken = default)
    {
        dbContext.HistorialLogin.Add(MapToEntity(registro));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainHistorial MapToDomain(EntityHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        UsuarioIntentado = x.UsuarioIntentado,
        Exitoso = x.Exitoso,
        Causa = x.Causa,
        DetalleError = x.DetalleError,
        DireccionIp = x.DireccionIp,
        AgenteUsuario = x.AgenteUsuario
    };

    private static EntityHistorial MapToEntity(DomainHistorial x) => new()
    {
        Id = x.Id,
        FechaHora = x.FechaHora,
        UsuarioIntentado = x.UsuarioIntentado,
        Exitoso = x.Exitoso,
        Causa = x.Causa,
        DetalleError = x.DetalleError,
        DireccionIp = x.DireccionIp,
        AgenteUsuario = x.AgenteUsuario
    };
}
