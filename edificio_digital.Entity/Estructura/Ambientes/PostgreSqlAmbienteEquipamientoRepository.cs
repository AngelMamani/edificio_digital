using edificio_digital.Entity.Data;
using edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento;
using Microsoft.EntityFrameworkCore;
using DomainLinea = edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento.AmbienteEquipamientoLinea;
using EntityLinea = edificio_digital.Entity.Model.AmbienteEquipamiento;

namespace edificio_digital.Entity.Estructura.Ambientes;

public class PostgreSqlAmbienteEquipamientoRepository(AppDbContext dbContext) : IAmbienteEquipamientoRepository
{
    public async Task<IReadOnlyList<DomainLinea>> ListByAmbienteAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default) =>
        await dbContext.AmbienteEquipamiento
            .AsNoTracking()
            .Where(x => x.AmbienteId == ambienteId)
            .Select(x => new DomainLinea
            {
                AmbienteId = x.AmbienteId,
                TipoEquipoId = x.TipoEquipoId,
                Cantidad = x.Cantidad
            })
            .ToListAsync(cancellationToken);

    public async Task ReplaceForAmbienteAsync(
        Guid ambienteId,
        IReadOnlyList<DomainLinea> lineas,
        CancellationToken cancellationToken = default)
    {
        var existentes = await dbContext.AmbienteEquipamiento
            .Where(x => x.AmbienteId == ambienteId)
            .ToListAsync(cancellationToken);

        dbContext.AmbienteEquipamiento.RemoveRange(existentes);

        foreach (var linea in lineas)
        {
            dbContext.AmbienteEquipamiento.Add(new EntityLinea
            {
                Id = Guid.NewGuid(),
                AmbienteId = ambienteId,
                TipoEquipoId = linea.TipoEquipoId,
                Cantidad = linea.Cantidad
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
