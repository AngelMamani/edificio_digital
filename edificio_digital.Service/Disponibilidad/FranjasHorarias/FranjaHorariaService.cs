using edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Service.Disponibilidad.FranjasHorarias;

// Casos de uso del catálogo de franjas: delega reglas a FranjaHoraria y valida unicidad día+horario.
public class FranjaHorariaService(
    IFranjaHorariaRepository franjaRepository,
    IFranjaHorariaQueryRepository franjaQueryRepository,
    IFranjaHorariaCommandRepository franjaCommandRepository,
    IAmbienteRepository ambienteRepository,
    IDisponibilidadAmbienteRepository disponibilidadRepository,
    IDisponibilidadAmbienteCommandRepository disponibilidadCommandRepository) : IFranjaHorariaService
{
    public async Task<IReadOnlyList<FranjaHorariaListItemDto>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default)
    {
        var franjas = await franjaRepository.ListAsync(diaSemana, cancellationToken);
        var items = new List<FranjaHorariaListItemDto>(franjas.Count);

        foreach (var franja in franjas)
        {
            var dto = ToListItemDto(franja);
            dto.TieneDisponibilidades = await franjaQueryRepository.TieneDisponibilidadesVinculadasAsync(
                franja.Id, cancellationToken);
            items.Add(dto);
        }

        return items;
    }

    public async Task<FranjaHorariaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var franja = await franjaQueryRepository.GetByIdAsync(id, cancellationToken);
        return franja is null ? null : ToDetailDto(franja);
    }

    public async Task<FranjaHorariaOperationResultDto> CreateAsync(
        CrearFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        FranjaHoraria franja;
        try
        {
            franja = CrearEntidadDesdeRequest(Guid.NewGuid(), request);
        }
        catch (Exception ex)
        {
            return Fail(ex.Message);
        }

        var validationError = franja.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await franjaQueryRepository.ExistsByDiaYHorarioAsync(
                franja.DiaSemana, franja.HoraInicio, franja.HoraFin, cancellationToken: cancellationToken))
            return Fail("Ya existe ese día y horario de reserva.");

        await franjaCommandRepository.AddAsync(franja, cancellationToken);
        await VincularAmbientesReservablesAsync(franja.Id, cancellationToken);

        return new FranjaHorariaOperationResultDto
        {
            IsSuccess = true,
            Message = "Horario de reserva guardado.",
            FranjaHorariaId = franja.Id
        };
    }

    public async Task<FranjaHorariaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await franjaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail(Mensajes.NoEncontrada);

        FranjaHoraria franja;
        try
        {
            franja = CrearEntidadDesdeRequest(id, request);
        }
        catch (Exception ex)
        {
            return Fail(ex.Message);
        }

        var validationError = franja.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await franjaQueryRepository.ExistsByDiaYHorarioAsync(
                franja.DiaSemana, franja.HoraInicio, franja.HoraFin, id, cancellationToken))
            return Fail("Ya existe otro horario con el mismo día y rango.");

        await franjaCommandRepository.UpdateAsync(franja, cancellationToken);

        return new FranjaHorariaOperationResultDto
        {
            IsSuccess = true,
            Message = "Horario de reserva actualizado.",
            FranjaHorariaId = id
        };
    }

    public async Task<FranjaHorariaOperationResultDto> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (await franjaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail(Mensajes.NoEncontrada);

        if (await franjaQueryRepository.TieneDisponibilidadesVinculadasAsync(id, cancellationToken))
            return Fail("No se puede eliminar: un ambiente usa este horario.");

        await franjaCommandRepository.DeleteAsync(id, cancellationToken);

        return new FranjaHorariaOperationResultDto
        {
            IsSuccess = true,
            Message = "Horario de reserva eliminado.",
            FranjaHorariaId = id
        };
    }

    private static FranjaHoraria CrearEntidadDesdeRequest(Guid id, CrearFranjaHorariaRequestDto request)
    {
        var error = ValidarHorasRequest(request.HoraInicio, request.HoraFin, out var inicio, out var fin);
        if (error is not null)
            throw new InvalidOperationException(error);

        return new FranjaHoraria
        {
            Id = id,
            DiaSemana = request.DiaSemana,
            HoraInicio = inicio,
            HoraFin = fin
        };
    }

    private static FranjaHoraria CrearEntidadDesdeRequest(Guid id, ActualizarFranjaHorariaRequestDto request)
    {
        var error = ValidarHorasRequest(request.HoraInicio, request.HoraFin, out var inicio, out var fin);
        if (error is not null)
            throw new InvalidOperationException(error);

        return new FranjaHoraria
        {
            Id = id,
            DiaSemana = request.DiaSemana,
            HoraInicio = inicio,
            HoraFin = fin
        };
    }

    private static string? ValidarHorasRequest(
        string horaInicioTexto,
        string horaFinTexto,
        out TimeOnly inicio,
        out TimeOnly fin)
    {
        inicio = default;
        fin = default;

        var errInicio = FranjaHorariaHoras.ValidarFormato(horaInicioTexto, "hora de inicio");
        if (errInicio is not null) return errInicio;

        var errFin = FranjaHorariaHoras.ValidarFormato(horaFinTexto, "hora de fin");
        if (errFin is not null) return errFin;

        if (!FranjaHorariaHoras.TryParse(horaInicioTexto, out inicio))
            return "La hora de inicio no es válida.";

        if (!FranjaHorariaHoras.TryParse(horaFinTexto, out fin))
            return "La hora de fin no es válida.";

        return null;
    }

    private static FranjaHorariaListItemDto ToListItemDto(FranjaHoraria f) => new()
    {
        Id = f.Id,
        DiaSemana = f.DiaSemana,
        HoraInicio = f.HoraInicio,
        HoraFin = f.HoraFin
    };

    private static FranjaHorariaDetailDto ToDetailDto(FranjaHoraria f) => new()
    {
        Id = f.Id,
        DiaSemana = f.DiaSemana,
        HoraInicio = f.HoraInicio,
        HoraFin = f.HoraFin
    };

    private async Task VincularAmbientesReservablesAsync(Guid franjaHorariaId, CancellationToken cancellationToken)
    {
        var ambientes = await ambienteRepository.ListAsync(soloPublicables: true, cancellationToken: cancellationToken);

        foreach (var ambiente in ambientes)
        {
            if (!string.Equals(ambiente.Estado, AmbienteEstados.Activo, StringComparison.OrdinalIgnoreCase))
                continue;

            var yaVinculado = await disponibilidadRepository.ListAsync(
                ambiente.Id,
                franjaHorariaId,
                cancellationToken: cancellationToken);

            if (yaVinculado.Count > 0)
                continue;

            await disponibilidadCommandRepository.AddAsync(new DisponibilidadAmbiente
            {
                Id = Guid.NewGuid(),
                AmbienteId = ambiente.Id,
                FranjaHorariaId = franjaHorariaId,
                VigenciaDesde = DateOnly.FromDateTime(DateTime.UtcNow),
                VigenciaHasta = null,
                Disponible = true
            }, cancellationToken);
        }
    }

    private static FranjaHorariaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };

    private static class Mensajes
    {
        public const string NoEncontrada = "Horario de reserva no encontrado.";
    }
}
