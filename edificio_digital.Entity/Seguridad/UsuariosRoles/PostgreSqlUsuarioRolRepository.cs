using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Seguridad.UsuariosRoles;
using Microsoft.EntityFrameworkCore;
using DomainUsuarioRol = edificio_digital.Models.Domain.Seguridad.UsuariosRoles.UsuarioRol;
using EntityUsuarioRol = edificio_digital.Entity.Model.Usuario.UsuarioRol;

namespace edificio_digital.Entity.Seguridad.UsuariosRoles;

// Persistencia PostgreSQL de asignaciones usuario-rol con vigencia (usuario.usuarios_roles).
public class PostgreSqlUsuarioRolRepository(AppDbContext dbContext)
    : IUsuarioRolRepository, IUsuarioRolQueryRepository, IUsuarioRolCommandRepository
{
    public async Task<IReadOnlyList<DomainUsuarioRol>> ListAsync(
        Guid? usuarioId = null,
        Guid? rolId = null,
        bool soloVigentes = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.UsuariosRoles.AsNoTracking();

        if (usuarioId.HasValue)
            query = query.Where(x => x.UsuarioId == usuarioId.Value);

        if (rolId.HasValue)
            query = query.Where(x => x.RolId == rolId.Value);

        if (soloVigentes)
        {
            var ahora = DateTime.UtcNow;
            query = query.Where(x =>
                x.VigenciaDesde <= ahora
                && (x.VigenciaHasta == null || x.VigenciaHasta > ahora));
        }

        return await query
            .OrderByDescending(x => x.VigenciaDesde)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainUsuarioRol?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.UsuariosRoles
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> ExistsVigenciaDuplicadaAsync(
        Guid usuarioId,
        Guid rolId,
        DateTime vigenciaDesde,
        Guid? excludeUsuarioRolId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.UsuariosRoles.AsNoTracking()
            .Where(x =>
                x.UsuarioId == usuarioId
                && x.RolId == rolId
                && x.VigenciaDesde == vigenciaDesde);

        if (excludeUsuarioRolId.HasValue)
            query = query.Where(x => x.Id != excludeUsuarioRolId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainUsuarioRol asignacion, CancellationToken cancellationToken = default)
    {
        dbContext.UsuariosRoles.Add(MapToEntity(asignacion));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DomainUsuarioRol asignacion, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.UsuariosRoles.FirstOrDefaultAsync(x => x.Id == asignacion.Id, cancellationToken)
            ?? throw new InvalidOperationException("Asignación usuario-rol no encontrada.");

        entity.VigenciaDesde = asignacion.VigenciaDesde;
        entity.VigenciaHasta = asignacion.VigenciaHasta;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task FinalizarVigenciaAsync(
        Guid usuarioRolId,
        DateTime vigenciaHasta,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.UsuariosRoles.FirstOrDefaultAsync(x => x.Id == usuarioRolId, cancellationToken)
            ?? throw new InvalidOperationException("Asignación usuario-rol no encontrada.");

        entity.VigenciaHasta = vigenciaHasta;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainUsuarioRol MapToDomain(EntityUsuarioRol x) => new()
    {
        Id = x.Id,
        UsuarioId = x.UsuarioId,
        RolId = x.RolId,
        VigenciaDesde = x.VigenciaDesde,
        VigenciaHasta = x.VigenciaHasta
    };

    private static EntityUsuarioRol MapToEntity(DomainUsuarioRol x) => new()
    {
        Id = x.Id,
        UsuarioId = x.UsuarioId,
        RolId = x.RolId,
        VigenciaDesde = x.VigenciaDesde,
        VigenciaHasta = x.VigenciaHasta
    };
}
