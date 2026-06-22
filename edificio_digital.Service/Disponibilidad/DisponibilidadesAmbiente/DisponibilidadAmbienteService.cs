using edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

namespace edificio_digital.Service.Disponibilidad.DisponibilidadesAmbiente;

// Casos de uso de disponibilidad por ambiente: delega reglas a DisponibilidadAmbiente y valida padres por Guid.
public class DisponibilidadAmbienteService(
    IDisponibilidadAmbienteRepository disponibilidadRepository,
    IDisponibilidadAmbienteQueryRepository disponibilidadQueryRepository,
    IDisponibilidadAmbienteCommandRepository disponibilidadCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IFranjaHorariaQueryRepository franjaQueryRepository,
    IFranjaHorariaRepository franjaRepository) : IDisponibilidadAmbienteService
{
    public async Task<IReadOnlyList<DisponibilidadAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? franjaHorariaId = null,
        bool soloDisponibles = false,
        DateOnly? vigenteEn = null,
        CancellationToken cancellationToken = default)
    {
        var items = await disponibilidadRepository.ListAsync(
            ambienteId, franjaHorariaId, soloDisponibles, vigenteEn, cancellationToken);

        var result = new List<DisponibilidadAmbienteListItemDto>(items.Count);
        foreach (var item in items)
        {
            var dto = ToListItemDto(item);
            if (await franjaQueryRepository.GetByIdAsync(item.FranjaHorariaId, cancellationToken) is { } franja)
            {
                dto.DiaSemana = franja.DiaSemana;
                dto.HoraInicio = franja.HoraInicio;
                dto.HoraFin = franja.HoraFin;
            }

            result.Add(dto);
        }

        return result;
    }

    public async Task<DisponibilidadAmbienteDetailDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await disponibilidadQueryRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<DisponibilidadAmbienteOperationResultDto> CreateAsync(
        CrearDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var refsError = await ValidarReferenciasAsync(request.AmbienteId, request.FranjaHorariaId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var duplicada = await disponibilidadRepository.ListAsync(
            request.AmbienteId,
            request.FranjaHorariaId,
            cancellationToken: cancellationToken);
        if (duplicada.Count > 0)
            return Fail("Este ambiente ya tiene vinculada esa franja horaria.");

        var disponibilidad = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = disponibilidad.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await disponibilidadCommandRepository.AddAsync(disponibilidad, cancellationToken);

        return new DisponibilidadAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Disponibilidad registrada correctamente.",
            DisponibilidadAmbienteId = disponibilidad.Id
        };
    }

    public async Task<DisponibilidadAmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await disponibilidadQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Disponibilidad no encontrada.");

        var refsError = await ValidarReferenciasAsync(request.AmbienteId, request.FranjaHorariaId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var duplicada = await disponibilidadRepository.ListAsync(
            request.AmbienteId,
            request.FranjaHorariaId,
            cancellationToken: cancellationToken);
        if (duplicada.Any(x => x.Id != id))
            return Fail("Este ambiente ya tiene vinculada esa franja horaria.");

        var disponibilidad = CrearEntidadDesdeRequest(id, request);

        var validationError = disponibilidad.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await disponibilidadCommandRepository.UpdateAsync(disponibilidad, cancellationToken);

        return new DisponibilidadAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Disponibilidad actualizada correctamente.",
            DisponibilidadAmbienteId = id
        };
    }

    public async Task<DisponibilidadAmbienteOperationResultDto> SetDisponibleAsync(
        Guid id,
        bool disponible,
        CancellationToken cancellationToken = default)
    {
        if (await disponibilidadQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Disponibilidad no encontrada.");

        await disponibilidadCommandRepository.SetDisponibleAsync(id, disponible, cancellationToken);

        return new DisponibilidadAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = disponible
                ? "Disponibilidad marcada como disponible."
                : "Disponibilidad marcada como no disponible.",
            DisponibilidadAmbienteId = id
        };
    }

    public async Task<DisponibilidadAmbienteOperationResultDto> VincularFranjasCatalogoAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(ambienteId, cancellationToken);
        if (ambiente is null)
            return Fail("El ambiente no existe.");

        if (ambiente.Estado != AmbienteEstados.Activo)
            return Fail("El ambiente no está activo.");

        if (!ambiente.Publicable)
            return Fail("El ambiente no está marcado como reservable.");

        var franjas = await franjaRepository.ListAsync(cancellationToken: cancellationToken);
        var vinculadas = 0;

        foreach (var franja in franjas)
        {
            var yaVinculado = await disponibilidadRepository.ListAsync(
                ambienteId,
                franja.Id,
                cancellationToken: cancellationToken);

            if (yaVinculado.Count > 0)
                continue;

            await disponibilidadCommandRepository.AddAsync(new DisponibilidadAmbiente
            {
                Id = Guid.NewGuid(),
                AmbienteId = ambienteId,
                FranjaHorariaId = franja.Id,
                VigenciaDesde = DateOnly.FromDateTime(DateTime.UtcNow),
                VigenciaHasta = null,
                Disponible = true
            }, cancellationToken);

            vinculadas++;
        }

        return new DisponibilidadAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = vinculadas == 0
                ? "El ambiente ya tenía todas las franjas del catálogo."
                : $"Se vincularon {vinculadas} franja(s) del catálogo.",
            DisponibilidadAmbienteId = ambienteId
        };
    }

    private static DisponibilidadAmbiente CrearEntidadDesdeRequest(
        Guid id,
        CrearDisponibilidadAmbienteRequestDto request) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        FranjaHorariaId = request.FranjaHorariaId,
        VigenciaDesde = request.VigenciaDesde,
        VigenciaHasta = request.VigenciaHasta,
        Disponible = request.Disponible
    };

    private static DisponibilidadAmbiente CrearEntidadDesdeRequest(
        Guid id,
        ActualizarDisponibilidadAmbienteRequestDto request) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        FranjaHorariaId = request.FranjaHorariaId,
        VigenciaDesde = request.VigenciaDesde,
        VigenciaHasta = request.VigenciaHasta,
        Disponible = request.Disponible
    };

    // Ambiente activo y franja existente (referencias por Guid, sin importar entidades de otros módulos).
    private async Task<string?> ValidarReferenciasAsync(
        Guid ambienteId,
        Guid franjaHorariaId,
        CancellationToken cancellationToken)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(ambienteId, cancellationToken);
        if (ambiente is null)
            return "El ambiente no existe.";

        if (ambiente.Estado != AmbienteEstados.Activo)
            return "El ambiente no está activo.";

        if (await franjaQueryRepository.GetByIdAsync(franjaHorariaId, cancellationToken) is null)
            return "La franja horaria no existe.";

        return null;
    }

    private static DisponibilidadAmbienteListItemDto ToListItemDto(DisponibilidadAmbiente d) => new()
    {
        Id = d.Id,
        AmbienteId = d.AmbienteId,
        FranjaHorariaId = d.FranjaHorariaId,
        VigenciaDesde = d.VigenciaDesde,
        VigenciaHasta = d.VigenciaHasta,
        Disponible = d.Disponible
    };

    private static DisponibilidadAmbienteDetailDto ToDetailDto(DisponibilidadAmbiente d) => new()
    {
        Id = d.Id,
        AmbienteId = d.AmbienteId,
        FranjaHorariaId = d.FranjaHorariaId,
        VigenciaDesde = d.VigenciaDesde,
        VigenciaHasta = d.VigenciaHasta,
        Disponible = d.Disponible
    };

    private static DisponibilidadAmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
