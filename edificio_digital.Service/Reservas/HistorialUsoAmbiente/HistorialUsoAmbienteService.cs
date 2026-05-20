using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Reservas.HistorialUsoAmbiente;
using HistorialUsoAmbienteRegistro = edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente.HistorialUsoAmbiente;

namespace edificio_digital.Service.Reservas.HistorialUsoAmbiente;

// Inicio y cierre de uso real de ambiente; delega reglas al dominio.
public class HistorialUsoAmbienteService(
    IHistorialUsoAmbienteRepository historialRepository,
    IHistorialUsoAmbienteQueryRepository historialQueryRepository,
    IHistorialUsoAmbienteCommandRepository historialCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IUsuarioQueryRepository usuarioQueryRepository,
    IReservaQueryRepository reservaQueryRepository) : IHistorialUsoAmbienteService
{
    public async Task<IReadOnlyList<HistorialUsoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        Guid? reservaId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default)
    {
        var items = await historialRepository.ListAsync(
            ambienteId, usuarioId, reservaId, soloUsosAbiertos, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<HistorialUsoAmbienteDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await historialQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<HistorialUsoAmbienteOperationResultDto> RegistrarInicioAsync(
        RegistrarInicioUsoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(request.AmbienteId, cancellationToken);
        if (ambiente is null)
            return Fail("El ambiente no existe.");

        if (ambiente.Estado != AmbienteEstados.Activo)
            return Fail("El ambiente no está activo.");

        if (request.UsuarioId is Guid usuarioId &&
            await usuarioQueryRepository.GetByIdAsync(usuarioId, cancellationToken) is null)
            return Fail("El usuario no existe.");

        if (request.ReservaId is Guid reservaId)
        {
            var reserva = await reservaQueryRepository.GetByIdAsync(reservaId, cancellationToken);
            if (reserva is null)
                return Fail("La reserva no existe.");

            if (reserva.AmbienteId != request.AmbienteId)
                return Fail("La reserva no corresponde al ambiente indicado.");
        }

        if (await historialQueryRepository.ExisteUsoAbiertoPorAmbienteAsync(
                request.AmbienteId, cancellationToken: cancellationToken))
            return Fail("El ambiente ya tiene un uso abierto.");

        var registro = new HistorialUsoAmbienteRegistro
        {
            Id = Guid.NewGuid(),
            AmbienteId = request.AmbienteId,
            UsuarioId = request.UsuarioId,
            ReservaId = request.ReservaId,
            Inicio = DateTime.UtcNow,
            TipoUso = HistorialUsoAmbienteRegistro.NormalizarTipoUso(request.TipoUso),
            Observacion = HistorialUsoAmbienteRegistro.NormalizarObservacion(request.Observacion)
        };

        var validationError = registro.ValidarRegistroInicio();
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.AddAsync(registro, cancellationToken);

        return new HistorialUsoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Uso de ambiente iniciado correctamente.",
            RegistroId = registro.Id
        };
    }

    public async Task<HistorialUsoAmbienteOperationResultDto> CerrarUsoAsync(
        Guid registroId,
        CerrarUsoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var registro = await historialQueryRepository.GetByIdAsync(registroId, cancellationToken);
        if (registro is null)
            return Fail("Registro de uso no encontrado.");

        var fin = DateTime.UtcNow;
        var observacion = HistorialUsoAmbienteRegistro.NormalizarObservacion(request.Observacion);

        var validationError = registro.ValidarCierre(fin, observacion);
        if (validationError is not null)
            return Fail(validationError);

        await historialCommandRepository.CerrarUsoAsync(registroId, fin, observacion, cancellationToken);

        return new HistorialUsoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Uso de ambiente cerrado correctamente.",
            RegistroId = registroId
        };
    }

    private static HistorialUsoAmbienteListItemDto ToListItemDto(HistorialUsoAmbienteRegistro h) => new()
    {
        Id = h.Id,
        AmbienteId = h.AmbienteId,
        UsuarioId = h.UsuarioId,
        ReservaId = h.ReservaId,
        Inicio = h.Inicio,
        Fin = h.Fin,
        TipoUso = h.TipoUso,
        Observacion = h.Observacion
    };

    private static HistorialUsoAmbienteDetailDto ToDetailDto(HistorialUsoAmbienteRegistro h) => new()
    {
        Id = h.Id,
        AmbienteId = h.AmbienteId,
        UsuarioId = h.UsuarioId,
        ReservaId = h.ReservaId,
        Inicio = h.Inicio,
        Fin = h.Fin,
        TipoUso = h.TipoUso,
        Observacion = h.Observacion
    };

    private static HistorialUsoAmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
