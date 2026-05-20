namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Puerto de lectura en listado: Infrastructure implementará consultas a recursos.equipos.
public interface IEquipoRepository
{
    // Lista equipos con filtros opcionales por ambiente, dependencia o solo operativos.
    Task<IReadOnlyList<Equipo>> ListAsync(
        Guid? ambienteId = null,
        Guid? dependenciaId = null,
        bool soloOperativos = false,
        CancellationToken cancellationToken = default);
}
