using edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Auditoria.BitacoraAuditoria;
using BitacoraAuditoriaRegistro = edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria.BitacoraAuditoria;

namespace edificio_digital.Service.Auditoria.BitacoraAuditoria;

// Casos de uso de bitácora: solo consulta y registro; delega reglas al dominio.
public class BitacoraAuditoriaService(
    IBitacoraAuditoriaRepository bitacoraRepository,
    IBitacoraAuditoriaQueryRepository bitacoraQueryRepository,
    IBitacoraAuditoriaCommandRepository bitacoraCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IBitacoraAuditoriaService
{
    public async Task<IReadOnlyList<BitacoraAuditoriaListItemDto>> ListAsync(
        string? tabla = null,
        Guid? actorUsuarioId = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var tablaFiltro = string.IsNullOrWhiteSpace(tabla)
            ? null
            : BitacoraAuditoriaRegistro.NormalizarTabla(tabla);

        var items = await bitacoraRepository.ListAsync(
            tablaFiltro, actorUsuarioId, dependenciaAmbitoId, desde, hasta, cancellationToken);

        var actores = await CargarNombresActoresAsync(items, cancellationToken);
        return items.Select(b => ToListItemDto(b, actores)).ToList();
    }

    public Task<bool> PerteneceADependenciaAsync(
        Guid id,
        Guid dependenciaId,
        CancellationToken cancellationToken = default) =>
        bitacoraRepository.PerteneceADependenciaAsync(id, dependenciaId, cancellationToken);

    public async Task<BitacoraAuditoriaDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await bitacoraQueryRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return null;

        var actores = await CargarNombresActoresAsync([item], cancellationToken);
        return ToDetailDto(item, actores);
    }

    public async Task<BitacoraAuditoriaOperationResultDto> RegistrarAsync(
        RegistrarBitacoraAuditoriaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.ActorUsuarioId is Guid actorId &&
            await usuarioQueryRepository.GetByIdAsync(actorId, cancellationToken) is null)
            return Fail("El usuario actor no existe.");

        var registro = new BitacoraAuditoriaRegistro
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.UtcNow,
            Tabla = BitacoraAuditoriaRegistro.NormalizarTabla(request.Tabla),
            RegistroId = request.RegistroId.Trim(),
            Accion = BitacoraAuditoriaRegistro.NormalizarAccion(request.Accion),
            ValoresAnterioresJson = request.ValoresAnterioresJson,
            ValoresNuevosJson = request.ValoresNuevosJson,
            DireccionIp = request.DireccionIp,
            AgenteUsuario = request.AgenteUsuario,
            ActorUsuarioId = request.ActorUsuarioId
        };

        var validationError = registro.ValidarRegistro();
        if (validationError is not null)
            return Fail(validationError);

        await bitacoraCommandRepository.AddAsync(registro, cancellationToken);

        return new BitacoraAuditoriaOperationResultDto
        {
            IsSuccess = true,
            Message = "Evento de bitácora registrado correctamente.",
            RegistroId = registro.Id
        };
    }

    private async Task<IReadOnlyDictionary<Guid, string>> CargarNombresActoresAsync(
        IReadOnlyList<BitacoraAuditoriaRegistro> items,
        CancellationToken cancellationToken)
    {
        var ids = items
            .Where(x => x.ActorUsuarioId.HasValue)
            .Select(x => x.ActorUsuarioId!.Value)
            .Distinct()
            .ToList();

        if (ids.Count == 0)
            return new Dictionary<Guid, string>();

        var map = new Dictionary<Guid, string>();
        foreach (var actorId in ids)
        {
            var usuario = await usuarioQueryRepository.GetByIdAsync(actorId, cancellationToken);
            if (usuario is not null)
                map[actorId] = usuario.NombreCompleto;
        }

        return map;
    }

    private static BitacoraAuditoriaListItemDto ToListItemDto(
        BitacoraAuditoriaRegistro b,
        IReadOnlyDictionary<Guid, string> actores) => new()
    {
        Id = b.Id,
        FechaHora = b.FechaHora,
        Tabla = b.Tabla,
        RegistroId = b.RegistroId,
        Accion = b.Accion,
        ActorUsuarioId = b.ActorUsuarioId,
        ActorNombre = b.ActorUsuarioId is Guid actorId && actores.TryGetValue(actorId, out var nombre)
            ? nombre
            : null
    };

    private static BitacoraAuditoriaDetailDto ToDetailDto(
        BitacoraAuditoriaRegistro b,
        IReadOnlyDictionary<Guid, string> actores) => new()
    {
        Id = b.Id,
        FechaHora = b.FechaHora,
        Tabla = b.Tabla,
        RegistroId = b.RegistroId,
        Accion = b.Accion,
        ValoresAnterioresJson = b.ValoresAnterioresJson,
        ValoresNuevosJson = b.ValoresNuevosJson,
        DireccionIp = b.DireccionIp,
        AgenteUsuario = b.AgenteUsuario,
        ActorUsuarioId = b.ActorUsuarioId,
        ActorNombre = b.ActorUsuarioId is Guid actorId && actores.TryGetValue(actorId, out var nombre)
            ? nombre
            : null
    };

    private static BitacoraAuditoriaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
