using edificio_digital.Entity.Data;
using edificio_digital.Entity.Model.Usuario;
using edificio_digital.Models.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using DomainUsuario = edificio_digital.Models.Domain.Usuarios.Usuario;
using EntityUsuario = edificio_digital.Entity.Model.Usuario.Usuario;

namespace edificio_digital.Entity.Usuarios;

// Persistencia PostgreSQL del módulo Usuarios (administración, no login directo).
public class PostgreSqlUsuarioRepository(AppDbContext dbContext)
    : IUsuarioRepository, IUsuarioQueryRepository, IUsuarioCommandRepository
{
    // Listado ordenado por nombre; adjunta roles vigentes a cada fila.
    public async Task<IReadOnlyList<DomainUsuario>> ListAsync(CancellationToken cancellationToken = default)
    {
        var usuarios = await dbContext.Usuarios
            .AsNoTracking()
            .OrderBy(x => x.NombreCompleto)
            .Select(x => MapToDomain(x))
            .ToListAsync(cancellationToken);

        await AttachActiveRolesAsync(usuarios, cancellationToken);
        return usuarios;
    }

    // Detalle por id con roles vigentes.
    public async Task<DomainUsuario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var usuario = await dbContext.Usuarios
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => MapToDomain(x))
            .FirstOrDefaultAsync(cancellationToken);

        if (usuario is null) return null;

        usuario.Roles = await LoadActiveRolesForUserAsync(id, cancellationToken);
        return usuario;
    }

    // Comprueba email duplicado (normalizado a minúsculas).
    public async Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLower();
        var query = dbContext.Usuarios.AsNoTracking().Where(x => x.Email.ToLower() == normalized);

        if (excludeUserId.HasValue)
            query = query.Where(x => x.Id != excludeUserId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    // Comprueba nombre de usuario duplicado.
    public async Task<bool> ExistsByNombreUsuarioAsync(
        string nombreUsuario,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = nombreUsuario.Trim().ToLower();
        var query = dbContext.Usuarios.AsNoTracking()
            .Where(x => x.NombreUsuario.ToLower() == normalized);

        if (excludeUserId.HasValue)
            query = query.Where(x => x.Id != excludeUserId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<int> CountActiveUsersWithRoleAsync(
        string roleCodigo,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var codigo = roleCodigo.Trim().ToLowerInvariant();
        var ahora = DateTime.UtcNow;

        var query = dbContext.UsuariosRoles
            .AsNoTracking()
            .Where(ur => ur.Usuario.Activo
                && ur.Rol.Codigo.ToLower() == codigo
                && ur.VigenciaDesde <= ahora
                && (ur.VigenciaHasta == null || ur.VigenciaHasta > ahora));

        if (excludeUserId.HasValue)
            query = query.Where(ur => ur.UsuarioId != excludeUserId.Value);

        return await query.Select(ur => ur.UsuarioId).Distinct().CountAsync(cancellationToken);
    }

    // Inserta usuario con hash de contraseña (ya hasheado en Application).
    public async Task AddAsync(
        DomainUsuario usuario,
        string contrasenaHash,
        CancellationToken cancellationToken = default)
    {
        dbContext.Usuarios.Add(new EntityUsuario
        {
            Id = usuario.Id,
            NombreUsuario = usuario.NombreUsuario,
            Email = usuario.Email,
            NombreCompleto = usuario.NombreCompleto,
            Tipo = usuario.Tipo,
            Activo = usuario.Activo,
            DependenciaId = usuario.DependenciaId,
            Contrasena = contrasenaHash
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Actualiza datos del usuario (no cambia contraseña aquí).
    public async Task UpdateAsync(DomainUsuario usuario, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == usuario.Id, cancellationToken)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        entity.NombreUsuario = usuario.NombreUsuario;
        entity.Email = usuario.Email;
        entity.NombreCompleto = usuario.NombreCompleto;
        entity.Tipo = usuario.Tipo;
        entity.Activo = usuario.Activo;
        entity.DependenciaId = usuario.DependenciaId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Activa o desactiva cuenta.
    public async Task SetActivoAsync(Guid userId, bool activo, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        entity.Activo = activo;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Cierra vigencia de roles actuales y asigna los nuevos códigos en usuarios_roles.
    public async Task ReplaceRolesAsync(
        Guid userId,
        IReadOnlyList<string> roleCodigos,
        CancellationToken cancellationToken = default)
    {
        var ahora = DateTime.UtcNow;

        var vigentes = await dbContext.UsuariosRoles
            .Where(ur => ur.UsuarioId == userId
                && ur.VigenciaDesde <= ahora
                && (ur.VigenciaHasta == null || ur.VigenciaHasta > ahora))
            .ToListAsync(cancellationToken);

        foreach (var ur in vigentes)
            ur.VigenciaHasta = ahora;

        var roles = await dbContext.Roles
            .AsNoTracking()
            .Where(r => roleCodigos.Contains(r.Codigo))
            .ToListAsync(cancellationToken);

        var asignados = 0;
        foreach (var codigo in roleCodigos.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var rol = roles.FirstOrDefault(r => r.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (rol is null) continue;

            asignados++;
            dbContext.UsuariosRoles.Add(new UsuarioRol
            {
                Id = Guid.NewGuid(),
                UsuarioId = userId,
                RolId = rol.Id,
                VigenciaDesde = ahora
            });
        }

        if (roleCodigos.Count > 0 && asignados == 0)
            throw new InvalidOperationException("Ninguno de los roles indicados existe en el catálogo de roles.");

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        var asignaciones = await dbContext.UsuariosRoles
            .Where(ur => ur.UsuarioId == userId)
            .ToListAsync(cancellationToken);
        dbContext.UsuariosRoles.RemoveRange(asignaciones);
        dbContext.Usuarios.Remove(entity);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EsViolacionForeignKey(ex))
        {
            throw new UsuarioConReferenciasException(innerException: ex);
        }
    }

    private static bool EsViolacionForeignKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return ex.InnerException is PostgresException { SqlState: "23503" }
            || msg.Contains("23503", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("fk_", StringComparison.OrdinalIgnoreCase);
    }

    private static DomainUsuario MapToDomain(EntityUsuario x) => new()
    {
        Id = x.Id,
        NombreUsuario = x.NombreUsuario,
        Email = x.Email,
        NombreCompleto = x.NombreCompleto,
        Tipo = x.Tipo,
        Activo = x.Activo,
        DependenciaId = x.DependenciaId
    };

    // Carga roles en lote para un listado de usuarios.
    private async Task AttachActiveRolesAsync(
        List<DomainUsuario> usuarios,
        CancellationToken cancellationToken)
    {
        if (usuarios.Count == 0) return;

        var rolesPorUsuario = await LoadActiveRolesByUserIdsAsync(
            usuarios.Select(u => u.Id).ToList(),
            cancellationToken);

        foreach (var usuario in usuarios)
        {
            if (rolesPorUsuario.TryGetValue(usuario.Id, out var roles))
                usuario.Roles = roles;
        }
    }

    private async Task<List<string>> LoadActiveRolesForUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var map = await LoadActiveRolesByUserIdsAsync([userId], cancellationToken);
        return map.TryGetValue(userId, out var roles) ? roles : [];
    }

    // Roles con vigencia abierta en usuarios_roles.
    private async Task<Dictionary<Guid, List<string>>> LoadActiveRolesByUserIdsAsync(
        IReadOnlyList<Guid> userIds,
        CancellationToken cancellationToken)
    {
        var ahora = DateTime.UtcNow;

        var filas = await dbContext.UsuariosRoles
            .AsNoTracking()
            .Where(ur => userIds.Contains(ur.UsuarioId)
                && ur.VigenciaDesde <= ahora
                && (ur.VigenciaHasta == null || ur.VigenciaHasta > ahora))
            .Select(ur => new { ur.UsuarioId, RolCodigo = ur.Rol.Codigo })
            .ToListAsync(cancellationToken);

        return filas
            .GroupBy(x => x.UsuarioId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.RolCodigo).Distinct().ToList());
    }
}
