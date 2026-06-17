using edificio_digital.Models.Domain.Auditoria.HistorialLogin;
using edificio_digital.Models.Auditoria.HistorialLogin;
using HistorialLoginRegistro = edificio_digital.Models.Domain.Auditoria.HistorialLogin.HistorialLogin;

namespace edificio_digital.Service.Auditoria.HistorialLogin;

// Casos de uso de historial de login: delega reglas al dominio (sin FK a usuarios).
public class HistorialLoginService(
    IHistorialLoginRepository historialRepository,
    IHistorialLoginQueryRepository historialQueryRepository,
    IHistorialLoginCommandRepository historialCommandRepository) : IHistorialLoginService
{
    public async Task<IReadOnlyList<HistorialLoginListItemDto>> ListAsync(
        string? usuarioIntentado = null,
        bool? exitoso = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var usuarioFiltro = string.IsNullOrWhiteSpace(usuarioIntentado)
            ? null
            : HistorialLoginRegistro.NormalizarUsuarioIntentado(usuarioIntentado);

        var items = await historialRepository.ListAsync(
            usuarioFiltro, exitoso, dependenciaAmbitoId, desde, hasta, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<bool> PerteneceADependenciaAsync(
        Guid id,
        Guid dependenciaId,
        CancellationToken cancellationToken = default)
    {
        var filtrados = await historialRepository.ListAsync(
            dependenciaAmbitoId: dependenciaId,
            cancellationToken: cancellationToken);

        return filtrados.Any(x => x.Id == id);
    }

    public async Task<HistorialLoginDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialLoginOperationResultDto> RegistrarAsync(
        RegistrarHistorialLoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var registro = new HistorialLoginRegistro
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.UtcNow,
            UsuarioIntentado = HistorialLoginRegistro.NormalizarUsuarioIntentado(request.UsuarioIntentado),
            Exitoso = request.Exitoso,
            Causa = request.Causa,
            DetalleError = request.DetalleError,
            DireccionIp = request.DireccionIp,
            AgenteUsuario = request.AgenteUsuario
        };

        var validationError = registro.ValidarRegistro();
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        return new HistorialLoginOperationResultDto
        {
            IsSuccess = true,
            Message = "Intento de login registrado correctamente.",
            RegistroId = registro.Id
        };
    }

    private static HistorialLoginListItemDto ToListItemDto(HistorialLoginRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        UsuarioIntentado = h.UsuarioIntentado,
        Exitoso = h.Exitoso,
        Causa = h.Causa
    };

    private static HistorialLoginDetailDto ToDetailDto(HistorialLoginRegistro h) => new()
    {
        Id = h.Id,
        FechaHora = h.FechaHora,
        UsuarioIntentado = h.UsuarioIntentado,
        Exitoso = h.Exitoso,
        Causa = h.Causa,
        DetalleError = h.DetalleError,
        DireccionIp = h.DireccionIp,
        AgenteUsuario = h.AgenteUsuario
    };

    private static HistorialLoginOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
