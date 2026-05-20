using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Recursos.Equipos;
using edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;
using HistorialUsoEquipoRegistro = edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo.HistorialUsoEquipo;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Recursos.HistorialUsoEquipo;

namespace edificio_digital.Service.Recursos.HistorialUsoEquipo;

// Inicio y cierre de sesiones de uso de equipo en un ambiente.
public class HistorialUsoEquipoService(
    IHistorialUsoEquipoRepository historialRepository,
    IHistorialUsoEquipoQueryRepository historialQueryRepository,
    IHistorialUsoEquipoCommandRepository historialCommandRepository,
    IEquipoQueryRepository equipoQueryRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IHistorialUsoEquipoService
{
    public async Task<IReadOnlyList<HistorialUsoEquipoListItemDto>> ListAsync(
        Guid? equipoId = null,
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default)
    {
        var items = await historialRepository.ListAsync(
            equipoId, ambienteId, usuarioId, soloUsosAbiertos, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<HistorialUsoEquipoDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialUsoEquipoOperationResultDto> RegistrarInicioAsync(
        RegistrarInicioUsoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var equipo = await equipoQueryRepository.GetByIdAsync(request.EquipoId, cancellationToken);
        if (equipo is null)
            return Fail("El equipo no existe.");

        if (!equipo.EstaOperativo)
            return Fail("El equipo no está en estado operativo.");

        if (equipo.AmbienteId != request.AmbienteId)
            return Fail("El equipo no pertenece al ambiente indicado.");

        if (await ambienteQueryRepository.GetByIdAsync(request.AmbienteId, cancellationToken) is null)
            return Fail("El ambiente no existe.");

        if (request.UsuarioId is Guid usuarioId &&
            await usuarioQueryRepository.GetByIdAsync(usuarioId, cancellationToken) is null)
            return Fail("El usuario no existe.");

        if (await historialQueryRepository.ExisteUsoAbiertoPorEquipoAsync(
                request.EquipoId, cancellationToken: cancellationToken))
            return Fail("El equipo ya tiene un uso abierto.");

        var registro = new HistorialUsoEquipoRegistro
        {
            Id = Guid.NewGuid(),
            EquipoId = request.EquipoId,
            AmbienteId = request.AmbienteId,
            UsuarioId = request.UsuarioId,
            Inicio = DateTime.UtcNow,
            Motivo = HistorialUsoEquipoRegistro.NormalizarMotivo(request.Motivo)
        };

        var validationError = registro.ValidarRegistroInicio();
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        return new HistorialUsoEquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Uso de equipo iniciado correctamente.",
            RegistroId = registro.Id
        };
    }

    public async Task<HistorialUsoEquipoOperationResultDto> CerrarUsoAsync(
        Guid registroId,
        CerrarUsoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var registro = await historialQueryRepository.GetByIdAsync(registroId, cancellationToken);
        if (registro is null)
            return Fail("Registro de uso no encontrado.");

        var fin = DateTime.UtcNow;
        var motivo = HistorialUsoEquipoRegistro.NormalizarMotivo(request.Motivo);

        var validationError = registro.ValidarCierre(fin, motivo);
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.CerrarUsoAsync(registroId, fin, motivo, cancellationToken);

        return new HistorialUsoEquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Uso de equipo cerrado correctamente.",
            RegistroId = registroId
        };
    }

    private static HistorialUsoEquipoListItemDto ToListItemDto(HistorialUsoEquipoRegistro h) => new()
    {
        Id = h.Id,
        EquipoId = h.EquipoId,
        AmbienteId = h.AmbienteId,
        UsuarioId = h.UsuarioId,
        Inicio = h.Inicio,
        Fin = h.Fin,
        Motivo = h.Motivo
    };

    private static HistorialUsoEquipoDetailDto ToDetailDto(HistorialUsoEquipoRegistro h) => new()
    {
        Id = h.Id,
        EquipoId = h.EquipoId,
        AmbienteId = h.AmbienteId,
        UsuarioId = h.UsuarioId,
        Inicio = h.Inicio,
        Fin = h.Fin,
        Motivo = h.Motivo
    };

    private static HistorialUsoEquipoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
