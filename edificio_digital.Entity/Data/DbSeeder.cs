using edificio_digital.Entity.Model;
using edificio_digital.Entity.Model.Usuario;
using edificio_digital.Models.Domain.Auth;
using edificio_digital.Models.Domain.Configuracion.Apariencia;
using edificio_digital.Models.Domain.Usuarios;
using RolNombresSistema = edificio_digital.Models.Domain.Seguridad.Roles.RolNombresSistema;
using Microsoft.EntityFrameworkCore;
using EntityUsuario = edificio_digital.Entity.Model.Usuario.Usuario;

namespace edificio_digital.Entity.Data;

/// <summary>
/// Orquestación de arranque: migraciones, datos de referencia (orden FK) y usuario admin.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        IPasswordHasher hasher,
        bool resetSeedCredentials = false,
        CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        var rolSuperAdmin = await EnsureRolAsync(
            db,
            UsuarioRolesProyeccion.SuperAdmin,
            RolNombresSistema.SuperAdmin,
            ct);
        var rolAdmin = await EnsureRolAsync(
            db,
            UsuarioRolesProyeccion.Admin,
            RolNombresSistema.Admin,
            ct);
        var rolSolicitante = await EnsureRolAsync(
            db,
            UsuarioRolesProyeccion.Solicitante,
            RolNombresSistema.Solicitante,
            ct);

        await CatalogSeeder.SeedReferenceDataAsync(db, rolAdmin.Id, ct);

        await EnsureUsuarioConRolAsync(
            db,
            hasher,
            email: UsuarioSistemaSeed.Email,
            nombreUsuario: UsuarioSistemaSeed.NombreUsuario,
            nombreCompleto: "Super administrador del sistema",
            tipo: UsuarioTipos.Administrador,
            contrasenaPlana: "admin",
            rol: rolSuperAdmin,
            resetSeedCredentials,
            ct);

        await AsegurarSuperAdminSinDependenciaAsync(db, ct);
        await RevocarRolLegacyDelSuperAdminAsync(db, rolAdmin.Id, ct);

        await EnsureConfiguracionAparienciaAsync(db, ct);

        await EnsureUsuarioConRolAsync(
            db,
            hasher,
            email: "solicitante@edificiodigital.com",
            nombreUsuario: "solicitante",
            nombreCompleto: "Usuario solicitante de prueba",
            tipo: UsuarioTipos.Usuario,
            contrasenaPlana: "solicitante",
            rol: rolSolicitante,
            resetSeedCredentials,
            ct);
    }

    private static async Task<Rol> EnsureRolAsync(AppDbContext db, string codigo, string nombre, CancellationToken ct)
    {
        var rol = await db.Roles.FirstOrDefaultAsync(r => r.Codigo == codigo, ct);
        if (rol is not null) return rol;

        rol = new Rol { Id = Guid.NewGuid(), Codigo = codigo, Nombre = nombre };
        db.Roles.Add(rol);
        await db.SaveChangesAsync(ct);
        return rol;
    }

    private static async Task EnsureUsuarioConRolAsync(
        AppDbContext db,
        IPasswordHasher hasher,
        string email,
        string nombreUsuario,
        string nombreCompleto,
        string tipo,
        string contrasenaPlana,
        Rol rol,
        bool resetSeedCredentials,
        CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (usuario is null)
        {
            usuario = new EntityUsuario
            {
                Id = Guid.NewGuid(),
                NombreUsuario = nombreUsuario,
                Email = email,
                NombreCompleto = nombreCompleto,
                Tipo = tipo,
                Activo = true,
                Contrasena = hasher.Hash(contrasenaPlana)
            };
            db.Usuarios.Add(usuario);
            await db.SaveChangesAsync(ct);
        }
        else
        {
            if (!usuario.Activo)
            {
                usuario.Activo = true;
                await db.SaveChangesAsync(ct);
            }

            if (resetSeedCredentials)
            {
                var contrasenaCambio = !hasher.Verify(contrasenaPlana, usuario.Contrasena);
                var datosCambio = usuario.Tipo != tipo
                    || usuario.NombreCompleto != nombreCompleto
                    || usuario.NombreUsuario != nombreUsuario;

                if (contrasenaCambio || datosCambio)
                {
                    if (contrasenaCambio) usuario.Contrasena = hasher.Hash(contrasenaPlana);
                    usuario.Tipo = tipo;
                    usuario.NombreCompleto = nombreCompleto;
                    usuario.NombreUsuario = nombreUsuario;
                    await db.SaveChangesAsync(ct);
                }
            }
        }

        await EnsureVigenteUsuarioRolAsync(db, usuario.Id, rol, ct);
    }

    private static async Task EnsureVigenteUsuarioRolAsync(
        AppDbContext db,
        Guid usuarioId,
        Rol rol,
        CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;

        var tieneVigente = await db.UsuariosRoles.AnyAsync(
            ur => ur.UsuarioId == usuarioId
                && ur.RolId == rol.Id
                && ur.VigenciaDesde <= ahora
                && (ur.VigenciaHasta == null || ur.VigenciaHasta > ahora),
            ct);

        if (tieneVigente) return;

        db.UsuariosRoles.Add(new UsuarioRol
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            RolId = rol.Id,
            VigenciaDesde = ahora
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task RevocarRolLegacyDelSuperAdminAsync(AppDbContext db, Guid rolAdminId, CancellationToken ct)
    {
        var superAdmin = await db.Usuarios.FirstOrDefaultAsync(
            u => u.Email == UsuarioSistemaSeed.Email,
            ct);
        if (superAdmin is null) return;

        var ahora = DateTime.UtcNow;
        var asignacionesAdmin = await db.UsuariosRoles
            .Where(ur => ur.UsuarioId == superAdmin.Id
                && ur.RolId == rolAdminId
                && ur.VigenciaDesde <= ahora
                && (ur.VigenciaHasta == null || ur.VigenciaHasta > ahora))
            .ToListAsync(ct);

        if (asignacionesAdmin.Count == 0) return;

        foreach (var asignacion in asignacionesAdmin)
            asignacion.VigenciaHasta = ahora;

        await db.SaveChangesAsync(ct);
    }

    private static async Task AsegurarSuperAdminSinDependenciaAsync(AppDbContext db, CancellationToken ct)
    {
        var superAdmin = await db.Usuarios.FirstOrDefaultAsync(
            u => u.Email == UsuarioSistemaSeed.Email,
            ct);
        if (superAdmin is null || superAdmin.DependenciaId is null)
            return;

        superAdmin.DependenciaId = null;
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureConfiguracionAparienciaAsync(AppDbContext db, CancellationToken ct)
    {
        var id = ConfiguracionAparienciaInstitucional.IdInstitucional;
        var existe = await db.ConfiguracionApariencia.AnyAsync(c => c.Id == id, ct);
        if (existe)
            return;

        var defaults = ConfiguracionAparienciaInstitucional.CrearPorDefecto();
        db.ConfiguracionApariencia.Add(new ConfiguracionAparienciaInstitucionalEntity
        {
            Id = defaults.Id,
            ModoOscuro = defaults.DarkMode,
            BotonPrimario = defaults.ButtonPrimary,
            BotonHover = defaults.ButtonHover,
            TablaEncabezadoFondo = defaults.TableHeaderBg,
            TablaEncabezadoTexto = defaults.TableHeaderText,
            TablaFilaAlterna = defaults.TableRowStripe,
            TablaFilaHover = defaults.TableRowHover,
            FondoSuperficie = defaults.SurfaceBg,
            ModificadoEn = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }
}
