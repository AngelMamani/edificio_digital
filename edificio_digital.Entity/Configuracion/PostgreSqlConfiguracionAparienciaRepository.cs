using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Configuracion.Apariencia;
using Microsoft.EntityFrameworkCore;
using DomainConfig = edificio_digital.Models.Domain.Configuracion.Apariencia.ConfiguracionAparienciaInstitucional;
using EntityConfig = edificio_digital.Entity.Model.ConfiguracionAparienciaInstitucionalEntity;

namespace edificio_digital.Entity.Configuracion;

public class PostgreSqlConfiguracionAparienciaRepository(AppDbContext dbContext) : IConfiguracionAparienciaRepository
{
    public async Task<DomainConfig?> GetAsync(CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ConfiguracionApariencia
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == DomainConfig.IdInstitucional, cancellationToken);

        return entity is null ? null : MapToDomain(entity);
    }

    public async Task UpsertAsync(DomainConfig configuracion, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ConfiguracionApariencia
            .FirstOrDefaultAsync(x => x.Id == DomainConfig.IdInstitucional, cancellationToken);

        if (entity is null)
        {
            dbContext.ConfiguracionApariencia.Add(MapToEntity(configuracion));
        }
        else
        {
            ApplyToEntity(entity, configuracion);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static DomainConfig MapToDomain(EntityConfig e) => new()
    {
        Id = e.Id,
        DarkMode = e.ModoOscuro,
        ButtonPrimary = e.BotonPrimario,
        ButtonHover = e.BotonHover,
        TableHeaderBg = e.TablaEncabezadoFondo,
        TableHeaderText = e.TablaEncabezadoTexto,
        TableRowStripe = e.TablaFilaAlterna,
        TableRowHover = e.TablaFilaHover,
        SurfaceBg = e.FondoSuperficie,
        ModificadoEn = e.ModificadoEn,
        ModificadoPorUsuarioId = e.ModificadoPorUsuarioId
    };

    private static EntityConfig MapToEntity(DomainConfig d) => new()
    {
        Id = DomainConfig.IdInstitucional,
        ModoOscuro = d.DarkMode,
        BotonPrimario = d.ButtonPrimary,
        BotonHover = d.ButtonHover,
        TablaEncabezadoFondo = d.TableHeaderBg,
        TablaEncabezadoTexto = d.TableHeaderText,
        TablaFilaAlterna = d.TableRowStripe,
        TablaFilaHover = d.TableRowHover,
        FondoSuperficie = d.SurfaceBg,
        ModificadoEn = d.ModificadoEn,
        ModificadoPorUsuarioId = d.ModificadoPorUsuarioId
    };

    private static void ApplyToEntity(EntityConfig e, DomainConfig d)
    {
        e.ModoOscuro = d.DarkMode;
        e.BotonPrimario = d.ButtonPrimary;
        e.BotonHover = d.ButtonHover;
        e.TablaEncabezadoFondo = d.TableHeaderBg;
        e.TablaEncabezadoTexto = d.TableHeaderText;
        e.TablaFilaAlterna = d.TableRowStripe;
        e.TablaFilaHover = d.TableRowHover;
        e.FondoSuperficie = d.SurfaceBg;
        e.ModificadoEn = d.ModificadoEn;
        e.ModificadoPorUsuarioId = d.ModificadoPorUsuarioId;
    }
}
