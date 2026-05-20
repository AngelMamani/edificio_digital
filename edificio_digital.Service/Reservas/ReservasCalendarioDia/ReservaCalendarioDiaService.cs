using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;
using edificio_digital.Models.Reservas.ReservasCalendarioDia;

namespace edificio_digital.Service.Reservas.ReservasCalendarioDia;

// Casos de uso del calendario por día: delega reglas a ReservaCalendarioDia y valida reserva padre.
public class ReservaCalendarioDiaService(
    IReservaCalendarioDiaRepository calendarioRepository,
    IReservaCalendarioDiaQueryRepository calendarioQueryRepository,
    IReservaCalendarioDiaCommandRepository calendarioCommandRepository,
    IReservaQueryRepository reservaQueryRepository) : IReservaCalendarioDiaService
{
    public async Task<IReadOnlyList<ReservaCalendarioDiaListItemDto>> ListAsync(
        Guid? reservaId = null,
        Guid? ambienteId = null,
        DateOnly? fecha = null,
        CancellationToken cancellationToken = default)
    {
        var items = await calendarioRepository.ListAsync(reservaId, ambienteId, fecha, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<ReservaCalendarioDiaDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await calendarioQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<ReservaCalendarioDiaOperationResultDto> CreateAsync(
        CrearReservaCalendarioDiaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var reservaError = await ValidarReservaParaCalendarioAsync(request.ReservaId, cancellationToken);
        if (reservaError is not null)
            return Fail(reservaError);

        var dia = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = dia.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await calendarioCommandRepository.AddAsync(dia, cancellationToken);

        return new ReservaCalendarioDiaOperationResultDto
        {
            IsSuccess = true,
            Message = "Día de calendario registrado correctamente.",
            ReservaCalendarioDiaId = dia.Id
        };
    }

    public async Task<ReservaCalendarioDiaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarReservaCalendarioDiaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await calendarioQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Registro de calendario no encontrado.");

        var reservaError = await ValidarReservaParaCalendarioAsync(existing.ReservaId, cancellationToken);
        if (reservaError is not null)
            return Fail(reservaError);

        var dia = new ReservaCalendarioDia
        {
            Id = id,
            ReservaId = existing.ReservaId,
            Fecha = request.Fecha,
            HoraInicio = request.HoraInicio,
            HoraFin = request.HoraFin,
            Estado = ReservaCalendarioDia.NormalizarEstado(request.Estado)
        };

        var validationError = dia.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await calendarioCommandRepository.UpdateAsync(dia, cancellationToken);

        return new ReservaCalendarioDiaOperationResultDto
        {
            IsSuccess = true,
            Message = "Día de calendario actualizado correctamente.",
            ReservaCalendarioDiaId = id
        };
    }

    public async Task<ReservaCalendarioDiaOperationResultDto> CambiarEstadoAsync(
        Guid id,
        string estado,
        CancellationToken cancellationToken = default)
    {
        if (await calendarioQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Registro de calendario no encontrado.");

        var estadoNormalizado = ReservaCalendarioDia.NormalizarEstado(estado);
        var estadoError = ReservaCalendarioDia.ValidarEstadoValor(estadoNormalizado);
        if (estadoError is not null)
            return Fail(estadoError);

        await calendarioCommandRepository.SetEstadoAsync(id, estadoNormalizado, cancellationToken);

        return new ReservaCalendarioDiaOperationResultDto
        {
            IsSuccess = true,
            Message = "Estado del día de calendario actualizado correctamente.",
            ReservaCalendarioDiaId = id
        };
    }

    private static ReservaCalendarioDia CrearEntidadDesdeRequest(
        Guid id,
        CrearReservaCalendarioDiaRequestDto request) => new()
    {
        Id = id,
        ReservaId = request.ReservaId,
        Fecha = request.Fecha,
        HoraInicio = request.HoraInicio,
        HoraFin = request.HoraFin,
        Estado = ReservaCalendarioDia.NormalizarEstado(request.Estado)
    };

    private async Task<string?> ValidarReservaParaCalendarioAsync(
        Guid reservaId,
        CancellationToken cancellationToken)
    {
        var reserva = await reservaQueryRepository.GetByIdAsync(reservaId, cancellationToken);
        if (reserva is null)
            return "La reserva no existe.";

        if (!reserva.PermiteGestionCalendario)
            return "La reserva no está en un estado que permita gestionar el calendario.";

        return null;
    }

    private static ReservaCalendarioDiaListItemDto ToListItemDto(ReservaCalendarioDia d) => new()
    {
        Id = d.Id,
        ReservaId = d.ReservaId,
        Fecha = d.Fecha,
        HoraInicio = d.HoraInicio,
        HoraFin = d.HoraFin,
        Estado = d.Estado
    };

    private static ReservaCalendarioDiaDetailDto ToDetailDto(ReservaCalendarioDia d) => new()
    {
        Id = d.Id,
        ReservaId = d.ReservaId,
        Fecha = d.Fecha,
        HoraInicio = d.HoraInicio,
        HoraFin = d.HoraFin,
        Estado = d.Estado
    };

    private static ReservaCalendarioDiaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
