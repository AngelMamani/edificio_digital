using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.TiposAmbiente;
using edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;
using HistorialTipoAmbienteRegistro = edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente.HistorialTipoAmbiente;
using edificio_digital.Models.Recursos.HistorialTipoAmbiente;

namespace edificio_digital.Service.Recursos.HistorialTipoAmbiente;

// Registra cambio de tipo en historial y sincroniza el ambiente (append + actualización).
public class HistorialTipoAmbienteService(
    IHistorialTipoAmbienteRepository historialRepository,
    IHistorialTipoAmbienteQueryRepository historialQueryRepository,
    IHistorialTipoAmbienteCommandRepository historialCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IAmbienteCommandRepository ambienteCommandRepository,
    ITipoAmbienteQueryRepository tipoAmbienteQueryRepository) : IHistorialTipoAmbienteService
{
    public async Task<IReadOnlyList<HistorialTipoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default)
    {
        var items = await historialRepository.ListAsync(ambienteId, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<HistorialTipoAmbienteDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialTipoAmbienteOperationResultDto> RegistrarCambioAsync(
        RegistrarCambioTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(request.AmbienteId, cancellationToken);
        if (ambiente is null)
            return Fail("El ambiente no existe.");

        var tipoAnterior = HistorialTipoAmbienteRegistro.NormalizarTipo(request.TipoAnterior);
        var tipoNuevo = HistorialTipoAmbienteRegistro.NormalizarTipo(request.TipoNuevo);

        if (!string.Equals(ambiente.Tipo, tipoAnterior, StringComparison.OrdinalIgnoreCase))
            return Fail("El tipo anterior no coincide con el tipo actual del ambiente.");

        var registro = new HistorialTipoAmbienteRegistro
        {
            Id = Guid.NewGuid(),
            AmbienteId = request.AmbienteId,
            TipoAnterior = tipoAnterior,
            TipoNuevo = tipoNuevo,
            MotivoCambio = HistorialTipoAmbienteRegistro.NormalizarMotivo(request.MotivoCambio),
            FechaCambio = DateTime.UtcNow
        };

        var validationError = registro.ValidarRegistro();
        if (validationError is not null)
            return Fail(validationError);

        if (!await tipoAmbienteQueryRepository.ExistsByCodigoAsync(tipoNuevo, cancellationToken: cancellationToken))
            return Fail($"El tipo '{tipoNuevo}' no existe en el catálogo.");

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        ambiente.Tipo = tipoNuevo;
        await ambienteCommandRepository.UpdateAsync(ambiente, cancellationToken);

        return new HistorialTipoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Cambio de tipo registrado correctamente.",
            RegistroId = registro.Id
        };
    }

    private static HistorialTipoAmbienteListItemDto ToListItemDto(HistorialTipoAmbienteRegistro h) => new()
    {
        Id = h.Id,
        AmbienteId = h.AmbienteId,
        TipoAnterior = h.TipoAnterior,
        TipoNuevo = h.TipoNuevo,
        MotivoCambio = h.MotivoCambio,
        FechaCambio = h.FechaCambio
    };

    private static HistorialTipoAmbienteDetailDto ToDetailDto(HistorialTipoAmbienteRegistro h) => new()
    {
        Id = h.Id,
        AmbienteId = h.AmbienteId,
        TipoAnterior = h.TipoAnterior,
        TipoNuevo = h.TipoNuevo,
        MotivoCambio = h.MotivoCambio,
        FechaCambio = h.FechaCambio
    };

    private static HistorialTipoAmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
