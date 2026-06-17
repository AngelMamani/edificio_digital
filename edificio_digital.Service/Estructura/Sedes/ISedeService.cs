using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Service.Estructura.Sedes;

// Contrato de sedes (RF01). Catálogo de sedes del edificio digital.
public interface ISedeService
{
    // Lista sedes; soloActivas=true filtra solo las vigentes.
    Task<IReadOnlyList<SedeListItemDto>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default);

    // Detalle por id; null si no existe.
    Task<SedeDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: valida datos y unicidad del código.
    Task<SedeOperationResultDto> CreateAsync(
        CrearSedeRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Actualiza código, nombre, dirección y activo.
    Task<SedeOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarSedeRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Activa o desactiva sin borrar (baja lógica).
    Task<SedeOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Borrado físico en BD; falla si hay edificios/dependencias o sede protegida del seed.
    Task<SedeOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
