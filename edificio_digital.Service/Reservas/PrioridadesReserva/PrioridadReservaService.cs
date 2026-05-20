using edificio_digital.Models.Domain.Reservas.PrioridadesReserva;
using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Reservas.PrioridadesReserva;

namespace edificio_digital.Service.Reservas.PrioridadesReserva;

// Casos de uso de prioridades de reserva: delega reglas a PrioridadReserva y valida rol por Guid.
public class PrioridadReservaService(
    IPrioridadReservaRepository prioridadRepository,
    IPrioridadReservaQueryRepository prioridadQueryRepository,
    IPrioridadReservaCommandRepository prioridadCommandRepository,
    IRolQueryRepository rolQueryRepository) : IPrioridadReservaService
{
    public async Task<IReadOnlyList<PrioridadReservaListItemDto>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var items = await prioridadRepository.ListAsync(soloActivas, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<PrioridadReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await prioridadQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<PrioridadReservaOperationResultDto> CreateAsync(
        CrearPrioridadReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var rolError = await ValidarRolSiAplicaAsync(request.RolId, cancellationToken);
        if (rolError is not null)
            return Fail(rolError);

        var prioridad = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = prioridad.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await prioridadCommandRepository.AddAsync(prioridad, cancellationToken);

        return new PrioridadReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Prioridad de reserva creada correctamente.",
            PrioridadReservaId = prioridad.Id
        };
    }

    public async Task<PrioridadReservaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPrioridadReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await prioridadQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Prioridad de reserva no encontrada.");

        var rolError = await ValidarRolSiAplicaAsync(request.RolId, cancellationToken);
        if (rolError is not null)
            return Fail(rolError);

        var prioridad = CrearEntidadDesdeRequest(id, request);

        var validationError = prioridad.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await prioridadCommandRepository.UpdateAsync(prioridad, cancellationToken);

        return new PrioridadReservaOperationResultDto
        {
            IsSuccess = true,
            Message = "Prioridad de reserva actualizada correctamente.",
            PrioridadReservaId = id
        };
    }

    public async Task<PrioridadReservaOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        CancellationToken cancellationToken = default)
    {
        if (await prioridadQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Prioridad de reserva no encontrada.");

        await prioridadCommandRepository.SetActivoAsync(id, activo, cancellationToken);

        return new PrioridadReservaOperationResultDto
        {
            IsSuccess = true,
            Message = activo
                ? "Prioridad activada correctamente."
                : "Prioridad desactivada correctamente.",
            PrioridadReservaId = id
        };
    }

    private static PrioridadReserva CrearEntidadDesdeRequest(Guid id, CrearPrioridadReservaRequestDto request) => new()
    {
        Id = id,
        RolId = request.RolId,
        TipoUsuario = PrioridadReserva.NormalizarTipoUsuario(request.TipoUsuario),
        NivelPrioridad = request.NivelPrioridad,
        AntelacionHoras = request.AntelacionHoras,
        Activo = request.Activo
    };

    private static PrioridadReserva CrearEntidadDesdeRequest(Guid id, ActualizarPrioridadReservaRequestDto request) => new()
    {
        Id = id,
        RolId = request.RolId,
        TipoUsuario = PrioridadReserva.NormalizarTipoUsuario(request.TipoUsuario),
        NivelPrioridad = request.NivelPrioridad,
        AntelacionHoras = request.AntelacionHoras,
        Activo = request.Activo
    };

    private async Task<string?> ValidarRolSiAplicaAsync(Guid? rolId, CancellationToken cancellationToken)
    {
        if (rolId is null)
            return null;

        if (await rolQueryRepository.GetByIdAsync(rolId.Value, cancellationToken) is null)
            return "El rol indicado no existe.";

        return null;
    }

    private static PrioridadReservaListItemDto ToListItemDto(PrioridadReserva p) => new()
    {
        Id = p.Id,
        RolId = p.RolId,
        TipoUsuario = p.TipoUsuario,
        NivelPrioridad = p.NivelPrioridad,
        AntelacionHoras = p.AntelacionHoras,
        Activo = p.Activo
    };

    private static PrioridadReservaDetailDto ToDetailDto(PrioridadReserva p) => new()
    {
        Id = p.Id,
        RolId = p.RolId,
        TipoUsuario = p.TipoUsuario,
        NivelPrioridad = p.NivelPrioridad,
        AntelacionHoras = p.AntelacionHoras,
        Activo = p.Activo
    };

    private static PrioridadReservaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
