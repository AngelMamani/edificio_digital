using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Recursos.BloqueosAmbiente;

namespace edificio_digital.Service.Recursos.BloqueosAmbiente;

// Bloqueo y desbloqueo de ambientes con trazabilidad de usuario.
public class BloqueoAmbienteService(
    IBloqueoAmbienteRepository bloqueoRepository,
    IBloqueoAmbienteQueryRepository bloqueoQueryRepository,
    IBloqueoAmbienteCommandRepository bloqueoCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IAmbienteCommandRepository ambienteCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IBloqueoAmbienteService
{
    public async Task<IReadOnlyList<BloqueoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var items = await bloqueoRepository.ListAsync(ambienteId, soloActivos, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<BloqueoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await bloqueoQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<BloqueoAmbienteOperationResultDto> CrearAsync(
        CrearBloqueoAmbienteRequestDto request,
        Guid bloqueadoPorUsuarioId,
        CancellationToken cancellationToken = default)
    {
        if (await ambienteQueryRepository.GetByIdAsync(request.AmbienteId, cancellationToken) is null)
            return Fail("El ambiente no existe.");

        if (await usuarioQueryRepository.GetByIdAsync(bloqueadoPorUsuarioId, cancellationToken) is null)
            return Fail("El usuario que bloquea no existe.");

        if (await bloqueoQueryRepository.ExisteBloqueoVigenteEnAmbienteAsync(
                request.AmbienteId, cancellationToken: cancellationToken))
            return Fail("El ambiente ya tiene un bloqueo vigente.");

        var bloqueo = new BloqueoAmbiente
        {
            Id = Guid.NewGuid(),
            AmbienteId = request.AmbienteId,
            BloqueadoPorUsuarioId = bloqueadoPorUsuarioId,
            MotivoBloqueo = BloqueoAmbiente.NormalizarMotivo(request.MotivoBloqueo),
            BloqueadoEn = DateTime.UtcNow,
            Activo = true
        };

        var validationError = bloqueo.ValidarRegistroBloqueo();
        if (validationError is not null)
            return Fail(validationError);

        await bloqueoCommandRepository.AddAsync(bloqueo, cancellationToken);

        await ambienteCommandRepository.SetEstadoAsync(
            request.AmbienteId,
            AmbienteEstados.Bloqueado,
            cancellationToken);

        return new BloqueoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Ambiente bloqueado correctamente.",
            BloqueoId = bloqueo.Id
        };
    }

    public async Task<BloqueoAmbienteOperationResultDto> DesbloquearAsync(
        Guid bloqueoId,
        Guid desbloqueadoPorUsuarioId,
        DesbloquearAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var bloqueo = await bloqueoQueryRepository.GetByIdAsync(bloqueoId, cancellationToken);
        if (bloqueo is null)
            return Fail("Bloqueo no encontrado.");

        if (await usuarioQueryRepository.GetByIdAsync(desbloqueadoPorUsuarioId, cancellationToken) is null)
            return Fail("El usuario que desbloquea no existe.");

        var motivo = BloqueoAmbiente.NormalizarMotivo(request.MotivoDesbloqueo);
        var desbloqueadoEn = DateTime.UtcNow;

        var validationError = bloqueo.ValidarDesbloqueo(desbloqueadoPorUsuarioId, motivo, desbloqueadoEn);
        if (validationError is not null)
            return Fail(validationError);

        await bloqueoCommandRepository.RegistrarDesbloqueoAsync(
            bloqueoId,
            desbloqueadoPorUsuarioId,
            motivo,
            desbloqueadoEn,
            cancellationToken);

        var sigueConBloqueoVigente = await bloqueoQueryRepository.ExisteBloqueoVigenteEnAmbienteAsync(
            bloqueo.AmbienteId,
            bloqueoId,
            cancellationToken);

        if (!sigueConBloqueoVigente)
        {
            await ambienteCommandRepository.SetEstadoAsync(
                bloqueo.AmbienteId,
                AmbienteEstados.Activo,
                cancellationToken);
        }

        return new BloqueoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Ambiente desbloqueado correctamente.",
            BloqueoId = bloqueoId
        };
    }

    private static BloqueoAmbienteListItemDto ToListItemDto(BloqueoAmbiente b) => new()
    {
        Id = b.Id,
        AmbienteId = b.AmbienteId,
        BloqueadoPorUsuarioId = b.BloqueadoPorUsuarioId,
        MotivoBloqueo = b.MotivoBloqueo,
        BloqueadoEn = b.BloqueadoEn,
        DesbloqueadoPorUsuarioId = b.DesbloqueadoPorUsuarioId,
        MotivoDesbloqueo = b.MotivoDesbloqueo,
        DesbloqueadoEn = b.DesbloqueadoEn,
        Activo = b.Activo
    };

    private static BloqueoAmbienteDetailDto ToDetailDto(BloqueoAmbiente b) => new()
    {
        Id = b.Id,
        AmbienteId = b.AmbienteId,
        BloqueadoPorUsuarioId = b.BloqueadoPorUsuarioId,
        MotivoBloqueo = b.MotivoBloqueo,
        BloqueadoEn = b.BloqueadoEn,
        DesbloqueadoPorUsuarioId = b.DesbloqueadoPorUsuarioId,
        MotivoDesbloqueo = b.MotivoDesbloqueo,
        DesbloqueadoEn = b.DesbloqueadoEn,
        Activo = b.Activo
    };

    private static BloqueoAmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
