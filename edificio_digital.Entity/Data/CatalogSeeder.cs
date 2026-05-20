using edificio_digital.Entity.Model;
using Microsoft.EntityFrameworkCore;
using static edificio_digital.Models.Domain.Estructura.Ambientes.AmbienteEstados;
using static edificio_digital.Models.Domain.Estructura.Ambientes.AmbienteTipos;
using static edificio_digital.Models.Domain.Estructura.Dependencias.DependenciaTipos;

namespace edificio_digital.Entity.Data;

// Datos de catálogo demo en orden FK. Idempotente por códigos; corrige valores legacy al reiniciar.
public static class CatalogSeeder
{
    public const string SedeCodigo = "SEDE-PRINCIPAL";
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
        var franja = await EnsureFranjaLaboralAsync(db, ct);
        var sede = await EnsureSedeAsync(db, ct);
        var edificio = await EnsureEdificioAsync(db, sede.Id, ct);
        var dependencia = await EnsureDependenciaAsync(db, sede.Id, ct);
        var piso = await EnsurePisoAsync(db, edificio.Id, ct);
        var ambiente = await EnsureAmbienteAsync(db, piso.Id, dependencia.Id, ct);
        await EnsureDisponibilidadAsync(db, ambiente.Id, franja.Id, ct);
        await EnsurePrioridadAdminAsync(db, rolAdminId, ct);
        await EnsureEquipoDemoAsync(db, ambiente.Id, dependencia.Id, ct);
    }

    private static async Task<FranjaHoraria> EnsureFranjaLaboralAsync(AppDbContext db, CancellationToken ct)
    {
        const int diaLunes = 1;
        var ini = new TimeOnly(8, 0);
        var fin = new TimeOnly(20, 0);

        var f = await db.FranjasHorarias.FirstOrDefaultAsync(
            x => x.DiaSemana == diaLunes && x.HoraInicio == ini && x.HoraFin == fin,
            ct);
        if (f is not null) return f;

        f = new FranjaHoraria
        {
            Id = Guid.NewGuid(),
            DiaSemana = diaLunes,
            HoraInicio = ini,
            HoraFin = fin
        };
        db.FranjasHorarias.Add(f);
        await db.SaveChangesAsync(ct);
        return f;
    }

    private static async Task<Sede> EnsureSedeAsync(AppDbContext db, CancellationToken ct)
    {
        var s = await db.Sedes.FirstOrDefaultAsync(x => x.Codigo == SedeCodigo, ct);
        if (s is not null) return s;

        s = new Sede
        {
            Id = Guid.NewGuid(),
            Codigo = SedeCodigo,
            Nombre = "Sede central",
            Direccion = "Dirección de demostración",
            Activo = true
        };
        db.Sedes.Add(s);
        await db.SaveChangesAsync(ct);
        return s;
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
