using edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;
using edificio_digital.Models.Auditoria.HistorialConfiguracion;
using HistorialConfiguracionRegistro = edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion.HistorialConfiguracion;

namespace edificio_digital.Service.Auditoria.HistorialConfiguracion;

// Casos de uso de historial de configuración: delega reglas al dominio.
public class HistorialConfiguracionService(
    IHistorialConfiguracionRepository historialRepository,
    IHistorialConfiguracionQueryRepository historialQueryRepository,
    IHistorialConfiguracionCommandRepository historialCommandRepository) : IHistorialConfiguracionService
{
    public async Task<IReadOnlyList<HistorialConfiguracionListItemDto>> ListAsync(
        string? modulo = null,
        string? claveConfiguracion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var moduloFiltro = string.IsNullOrWhiteSpace(modulo)
            ? null
            : HistorialConfiguracionRegistro.NormalizarModulo(modulo);

        var items = await historialRepository.ListAsync(
            moduloFiltro, claveConfiguracion, desde, hasta, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<HistorialConfiguracionDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialConfiguracionOperationResultDto> RegistrarAsync(
        RegistrarHistorialConfiguracionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var registro = new HistorialConfiguracionRegistro
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.UtcNow,
            Modulo = HistorialConfiguracionRegistro.NormalizarModulo(request.Modulo),
            ClaveConfiguracion = HistorialConfiguracionRegistro.NormalizarClave(request.ClaveConfiguracion),
            ValorAnterior = request.ValorAnterior,
            ValorNuevo = request.ValorNuevo,
            Accion = HistorialConfiguracionRegistro.NormalizarAccion(request.Accion),
            EjecutadoPor = request.EjecutadoPor,
            Observacion = request.Observacion
        };

        var validationError = registro.ValidarRegistro();
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        return new HistorialConfiguracionOperationResultDto
        {
            IsSuccess = true,
            Message = "Cambio de configuración registrado correctamente.",
            RegistroId = registro.Id
        };
    }

    private static HistorialConfiguracionListItemDto ToListItemDto(HistorialConfiguracionRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        Modulo = h.Modulo,
        ClaveConfiguracion = h.ClaveConfiguracion,
        Accion = h.Accion,
        EjecutadoPor = h.EjecutadoPor
    };

    private static HistorialConfiguracionDetailDto ToDetailDto(HistorialConfiguracionRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        Modulo = h.Modulo,
        ClaveConfiguracion = h.ClaveConfiguracion,
        ValorAnterior = h.ValorAnterior,
        ValorNuevo = h.ValorNuevo,
        Accion = h.Accion,
        EjecutadoPor = h.EjecutadoPor,
        Observacion = h.Observacion
    };

    private static HistorialConfiguracionOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
