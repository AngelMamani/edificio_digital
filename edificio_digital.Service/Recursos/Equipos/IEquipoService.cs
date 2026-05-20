using edificio_digital.Models.Recursos.Equipos;

namespace edificio_digital.Service.Recursos.Equipos;

// Contrato de equipamiento patrimonial (RF03).
public interface IEquipoService
{
    Task<IReadOnlyList<EquipoListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? dependenciaId = null,
        bool soloOperativos = false,
        CancellationToken cancellationToken = default);

    Task<EquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<EquipoOperationResultDto> CreateAsync(
        CrearEquipoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<EquipoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarEquipoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<EquipoOperationResultDto> SetEstadoAsync(
        Guid id,
        string estado,
        CancellationToken cancellationToken = default);
}
