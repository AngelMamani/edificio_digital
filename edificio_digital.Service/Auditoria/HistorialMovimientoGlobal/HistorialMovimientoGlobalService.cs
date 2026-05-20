using edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;
using edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;
using HistorialMovimientoGlobalRegistro = edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal.HistorialMovimientoGlobal;

namespace edificio_digital.Service.Auditoria.HistorialMovimientoGlobal;

// Casos de uso de movimiento global: delega reglas al dominio.
public class HistorialMovimientoGlobalService(
    IHistorialMovimientoGlobalRepository historialRepository,
    IHistorialMovimientoGlobalQueryRepository historialQueryRepository,
    IHistorialMovimientoGlobalCommandRepository historialCommandRepository) : IHistorialMovimientoGlobalService
{
    public async Task<IReadOnlyList<HistorialMovimientoGlobalListItemDto>> ListAsync(
        string? entidad = null,
        string? entidadId = null,
        string? accion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var entidadFiltro = string.IsNullOrWhiteSpace(entidad)
            ? null
            : HistorialMovimientoGlobalRegistro.NormalizarEntidad(entidad);

        var accionFiltro = string.IsNullOrWhiteSpace(accion)
            ? null
            : HistorialMovimientoGlobalRegistro.NormalizarAccion(accion);

        var items = await historialRepository.ListAsync(
            entidadFiltro, entidadId, accionFiltro, desde, hasta, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<HistorialMovimientoGlobalDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialMovimientoGlobalOperationResultDto> RegistrarAsync(
        RegistrarHistorialMovimientoGlobalRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var registro = new HistorialMovimientoGlobalRegistro
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.UtcNow,
            Entidad = HistorialMovimientoGlobalRegistro.NormalizarEntidad(request.Entidad),
            EntidadId = request.EntidadId,
            Accion = HistorialMovimientoGlobalRegistro.NormalizarAccion(request.Accion),
            CreadoPor = request.CreadoPor,
            ModificadoPor = request.ModificadoPor,
            EliminadoPor = request.EliminadoPor,
            Motivo = request.Motivo,
            DetalleJson = request.DetalleJson
        };

        var validationError = registro.ValidarRegistro();
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        return new HistorialMovimientoGlobalOperationResultDto
        {
            IsSuccess = true,
            Message = "Movimiento global registrado correctamente.",
            RegistroId = registro.Id
        };
    }

    private static HistorialMovimientoGlobalListItemDto ToListItemDto(HistorialMovimientoGlobalRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        Entidad = h.Entidad,
        EntidadId = h.EntidadId,
        Accion = h.Accion
    };

    private static HistorialMovimientoGlobalDetailDto ToDetailDto(HistorialMovimientoGlobalRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        Entidad = h.Entidad,
        EntidadId = h.EntidadId,
        Accion = h.Accion,
        CreadoPor = h.CreadoPor,
        ModificadoPor = h.ModificadoPor,
        EliminadoPor = h.EliminadoPor,
        Motivo = h.Motivo,
        DetalleJson = h.DetalleJson
    };

    private static HistorialMovimientoGlobalOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
