using edificio_digital.Entity.Model;
using Microsoft.EntityFrameworkCore;
using static edificio_digital.Models.Domain.Estructura.Ambientes.AmbienteEstados;
using static edificio_digital.Models.Domain.Estructura.Ambientes.AmbienteTipos;
using static edificio_digital.Models.Domain.Estructura.Dependencias.DependenciaTipos;

namespace edificio_digital.Entity.Data;

// Datos de catálogo demo en orden FK. Idempotente por códigos; corrige valores legacy al reiniciar.
public static class CatalogSeeder
{
    public const string EdificioCodigo = "ED-A";
    public const string DependenciaCodigo = "DEP-SISTEMAS";
    public const string AmbienteCodigo = "AMB-101";
    public const string EquipoPatrimonio = "PAT-DEMO-001";

    // Valores alineados con Domain + Application (catálogos en mayúsculas).
    private const string DependenciaTipoDemo = AreaAdministrativa;
    private const string AmbienteTipoDemo = Aula;
    private const string AmbienteEstadoDemo = Activo;
    private const string EquipoEstadoDemo = "ACTIVO";

    // Orden: franjas → sede → edificio → dependencia → piso → ambiente → disponibilidad → prioridad → equipo.
    public static async Task SeedReferenceDataAsync(AppDbContext db, Guid rolAdminId, CancellationToken ct = default)
    {
        await EnsureTiposAmbienteAsync(db, ct);
        await EnsureTiposEquipoAsync(db, ct);
        await EnsureFranjasLaboralesSemanaAsync(db, ct);
        await EnsureDisponibilidadAmbientesPublicablesAsync(db, ct);
        await EnsurePrioridadAdminAsync(db, rolAdminId, ct);
    }

    private static async Task EnsureTiposAmbienteAsync(AppDbContext db, CancellationToken ct)
    {
        foreach (var (codigo, nombre) in Models.Domain.Estructura.TiposAmbiente.TipoAmbienteCatalogoSeed.Items)
        {
            var normalized = codigo.Trim().ToUpperInvariant();
            var existing = await db.TiposAmbiente.FirstOrDefaultAsync(
                x => x.Codigo.ToUpper() == normalized, ct);

            if (existing is null)
            {
                db.TiposAmbiente.Add(new TipoAmbiente
                {
                    Id = Guid.NewGuid(),
                    Codigo = normalized,
                    Nombre = nombre
                });
                continue;
            }

            if (!string.Equals(existing.Nombre, nombre, StringComparison.Ordinal))
            {
                existing.Nombre = nombre;
                await db.SaveChangesAsync(ct);
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureTiposEquipoAsync(AppDbContext db, CancellationToken ct)
    {
        foreach (var (codigo, nombre) in Models.Domain.Estructura.TiposEquipo.TipoEquipoCatalogoSeed.Items)
        {
            var normalized = codigo.Trim().ToUpperInvariant();
            var existing = await db.TiposEquipo.FirstOrDefaultAsync(
                x => x.Codigo.ToUpper() == normalized, ct);

            if (existing is null)
            {
                db.TiposEquipo.Add(new TipoEquipo
                {
                    Id = Guid.NewGuid(),
                    Codigo = normalized,
                    Nombre = nombre
                });
                continue;
            }

            if (!string.Equals(existing.Nombre, nombre, StringComparison.Ordinal))
                existing.Nombre = nombre;
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureFranjasLaboralesSemanaAsync(AppDbContext db, CancellationToken ct)
    {
        var ini = new TimeOnly(8, 0);
        var fin = new TimeOnly(19, 0);
        var finLegacy = new TimeOnly(20, 0);

        for (var dia = 1; dia <= 5; dia++)
        {
            var existe = await db.FranjasHorarias.AnyAsync(
                x => x.DiaSemana == dia && x.HoraInicio == ini && x.HoraFin == fin,
                ct);

            if (existe)
                continue;

            var legacy = await db.FranjasHorarias.FirstOrDefaultAsync(
                x => x.DiaSemana == dia && x.HoraInicio == ini && x.HoraFin == finLegacy,
                ct);

            if (legacy is not null)
            {
                legacy.HoraFin = fin;
                await db.SaveChangesAsync(ct);
                continue;
            }

            db.FranjasHorarias.Add(new FranjaHoraria
            {
                Id = Guid.NewGuid(),
                DiaSemana = dia,
                HoraInicio = ini,
                HoraFin = fin
            });

            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task EnsureDisponibilidadAmbientesPublicablesAsync(AppDbContext db, CancellationToken ct)
    {
        var franjas = await db.FranjasHorarias.AsNoTracking().Select(x => x.Id).ToListAsync(ct);
        if (franjas.Count == 0)
            return;

        var ambientes = await db.Ambientes
            .AsNoTracking()
            .Where(x => x.Publicable && x.Estado == AmbienteEstadoDemo)
            .Select(x => x.Id)
            .ToListAsync(ct);

        foreach (var ambienteId in ambientes)
        {
            foreach (var franjaId in franjas)
                await EnsureDisponibilidadAsync(db, ambienteId, franjaId, ct);
        }
    }

    private static async Task<Edificio> EnsureEdificioAsync(AppDbContext db, Guid sedeId, CancellationToken ct)
    {
        var e = await db.Edificios.FirstOrDefaultAsync(x => x.SedeId == sedeId && x.Codigo == EdificioCodigo, ct);
        if (e is not null) return e;

        e = new Edificio
        {
            Id = Guid.NewGuid(),
            SedeId = sedeId,
            Codigo = EdificioCodigo,
            Nombre = "Edificio A",
            TotalPisos = 3,
            Activo = true
        };
        db.Edificios.Add(e);
        await db.SaveChangesAsync(ct);
        return e;
    }

    private static async Task<Dependencia> EnsureDependenciaAsync(AppDbContext db, Guid sedeId, CancellationToken ct)
    {
        var d = await db.Dependencias.FirstOrDefaultAsync(x => x.SedeId == sedeId && x.Codigo == DependenciaCodigo, ct);
        if (d is null)
        {
            d = new Dependencia
            {
                Id = Guid.NewGuid(),
                SedeId = sedeId,
                Codigo = DependenciaCodigo,
                Nombre = "Sistemas",
                Tipo = DependenciaTipoDemo,
                Activo = true
            };
            db.Dependencias.Add(d);
            await db.SaveChangesAsync(ct);
            return d;
        }

        // Corrige registros demo creados con valores legacy (p. ej. "Académica").
        var changed = false;
        if (!string.Equals(d.Tipo, DependenciaTipoDemo, StringComparison.Ordinal))
        {
            d.Tipo = DependenciaTipoDemo;
            changed = true;
        }

        if (!d.Activo)
        {
            d.Activo = true;
            changed = true;
        }

        if (changed)
            await db.SaveChangesAsync(ct);

        return d;
    }

    private static async Task<Piso> EnsurePisoAsync(AppDbContext db, Guid edificioId, CancellationToken ct)
    {
        const int numero = 1;
        var p = await db.Pisos.FirstOrDefaultAsync(x => x.EdificioId == edificioId && x.Numero == numero, ct);
        if (p is not null) return p;

        p = new Piso
        {
            Id = Guid.NewGuid(),
            EdificioId = edificioId,
            Numero = numero,
            Nombre = "Planta baja",
            Activo = true
        };
        db.Pisos.Add(p);
        await db.SaveChangesAsync(ct);
        return p;
    }

    private static async Task<Ambiente> EnsureAmbienteAsync(AppDbContext db, Guid pisoId, Guid dependenciaId, CancellationToken ct)
    {
        var a = await db.Ambientes.FirstOrDefaultAsync(x => x.PisoId == pisoId && x.Codigo == AmbienteCodigo, ct);
        if (a is null)
        {
            a = new Ambiente
            {
                Id = Guid.NewGuid(),
                PisoId = pisoId,
                DependenciaId = dependenciaId,
                Codigo = AmbienteCodigo,
                Nombre = "Aula / sala 101",
                Tipo = AmbienteTipoDemo,
                AforoMaximo = 30,
                Estado = AmbienteEstadoDemo,
                Publicable = true
            };
            db.Ambientes.Add(a);
            await db.SaveChangesAsync(ct);
            return a;
        }

        // Corrige demo legacy: tipo "Aula", estado "Operativo", etc.
        var changed = false;
        if (!string.Equals(a.Tipo, AmbienteTipoDemo, StringComparison.Ordinal))
        {
            a.Tipo = AmbienteTipoDemo;
            changed = true;
        }

        if (!string.Equals(a.Estado, AmbienteEstadoDemo, StringComparison.Ordinal))
        {
            a.Estado = AmbienteEstadoDemo;
            changed = true;
        }

        if (a.DependenciaId != dependenciaId)
        {
            a.DependenciaId = dependenciaId;
            changed = true;
        }

        if (!a.Publicable)
        {
            a.Publicable = true;
            changed = true;
        }

        if (changed)
            await db.SaveChangesAsync(ct);

        return a;
    }

    private static async Task EnsureDisponibilidadAsync(AppDbContext db, Guid ambienteId, Guid franjaId, CancellationToken ct)
    {
        var existe = await db.DisponibilidadesAmbiente.AnyAsync(
            d => d.AmbienteId == ambienteId && d.FranjaHorariaId == franjaId,
            ct);
        if (existe) return;

        db.DisponibilidadesAmbiente.Add(new DisponibilidadAmbiente
        {
            Id = Guid.NewGuid(),
            AmbienteId = ambienteId,
            FranjaHorariaId = franjaId,
            VigenciaDesde = DateOnly.FromDateTime(DateTime.UtcNow),
            VigenciaHasta = null,
            Disponible = true
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsurePrioridadAdminAsync(AppDbContext db, Guid rolAdminId, CancellationToken ct)
    {
        var existe = await db.PrioridadesReserva.AnyAsync(
            p => p.RolId == rolAdminId && p.NivelPrioridad == 1 && p.Activo,
            ct);
        if (existe) return;

        db.PrioridadesReserva.Add(new PrioridadReserva
        {
            Id = Guid.NewGuid(),
            RolId = rolAdminId,
            TipoUsuario = null,
            NivelPrioridad = 1,
            AntelacionHoras = 0,
            Activo = true
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureEquipoDemoAsync(AppDbContext db, Guid ambienteId, Guid dependenciaId, CancellationToken ct)
    {
        var e = await db.Equipos.FirstOrDefaultAsync(x => x.CodigoPatrimonial == EquipoPatrimonio, ct);
        if (e is null)
        {
            db.Equipos.Add(new Equipo
            {
                Id = Guid.NewGuid(),
                AmbienteId = ambienteId,
                DependenciaId = dependenciaId,
                CodigoPatrimonial = EquipoPatrimonio,
                Serie = null,
                Nombre = "Proyector demo",
                Tipo = "PROYECCION",
                Estado = EquipoEstadoDemo
            });
            await db.SaveChangesAsync(ct);
            return;
        }

        var changed = false;
        if (!string.Equals(e.Estado, EquipoEstadoDemo, StringComparison.Ordinal))
        {
            e.Estado = EquipoEstadoDemo;
            changed = true;
        }

        if (e.AmbienteId != ambienteId)
        {
            e.AmbienteId = ambienteId;
            changed = true;
        }

        if (e.DependenciaId != dependenciaId)
        {
            e.DependenciaId = dependenciaId;
            changed = true;
        }

        if (changed)
            await db.SaveChangesAsync(ct);
    }
}
