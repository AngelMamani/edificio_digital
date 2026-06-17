namespace edificio_digital.Models.Domain.Configuracion.Apariencia;

public interface IConfiguracionAparienciaRepository
{
    Task<ConfiguracionAparienciaInstitucional?> GetAsync(CancellationToken cancellationToken = default);
    Task UpsertAsync(ConfiguracionAparienciaInstitucional configuracion, CancellationToken cancellationToken = default);
}
