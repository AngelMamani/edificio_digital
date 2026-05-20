using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Service.Disponibilidad.FranjasHorarias;

// Casos de uso del catálogo de franjas: delega reglas a FranjaHoraria y valida unicidad día+horario.
public class FranjaHorariaService(
    IFranjaHorariaRepository franjaRepository,
    IFranjaHorariaQueryRepository franjaQueryRepository,
    IFranjaHorariaCommandRepository franjaCommandRepository) : IFranjaHorariaService
{
    public async Task<IReadOnlyList<FranjaHorariaListItemDto>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default)
    {
        var franjas = await franjaRepository.ListAsync(diaSemana, cancellationToken);
        return franjas.Select(ToListItemDto).ToList();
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
        var franja = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = franja.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await franjaQueryRepository.ExistsByDiaYHorarioAsync(
                franja.DiaSemana, franja.HoraInicio, franja.HoraFin, cancellationToken: cancellationToken))
            return Fail("Ya existe una franja con el mismo día y horario.");

        await franjaCommandRepository.AddAsync(franja, cancellationToken);

        return new FranjaHorariaOperationResultDto
        {
            IsSuccess = true,
            Message = "Franja horaria creada correctamente.",
            FranjaHorariaId = franja.Id
        };
    }

    public async Task<FranjaHorariaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await franjaQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Franja horaria no encontrada.");

        var franja = CrearEntidadDesdeRequest(id, request);

        var validationError = franja.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await franjaQueryRepository.ExistsByDiaYHorarioAsync(
                franja.DiaSemana, franja.HoraInicio, franja.HoraFin, id, cancellationToken))
            return Fail("Ya existe otra franja con el mismo día y horario.");

        await franjaCommandRepository.UpdateAsync(franja, cancellationToken);

        return new FranjaHorariaOperationResultDto
        {
            IsSuccess = true,
            Message = "Franja horaria actualizada correctamente.",
            FranjaHorariaId = id
        };
    }

    private static FranjaHoraria CrearEntidadDesdeRequest(Guid id, CrearFranjaHorariaRequestDto request) => new()
    {
        Id = id,
        DiaSemana = request.DiaSemana,
        HoraInicio = request.HoraInicio,
        HoraFin = request.HoraFin
    };

    private static FranjaHoraria CrearEntidadDesdeRequest(Guid id, ActualizarFranjaHorariaRequestDto request) => new()
    {
        Id = id,
        DiaSemana = request.DiaSemana,
        HoraInicio = request.HoraInicio,
        HoraFin = request.HoraFin
    };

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

    private static FranjaHorariaOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
