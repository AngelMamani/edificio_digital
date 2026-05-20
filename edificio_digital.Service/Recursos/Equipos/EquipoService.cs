using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Domain.Estructura.Dependencias;
using edificio_digital.Models.Domain.Recursos.Equipos;
using edificio_digital.Models.Recursos.Equipos;

namespace edificio_digital.Service.Recursos.Equipos;

// Casos de uso de equipos: orquesta puertos y delega reglas de negocio a la entidad Equipo.
public class EquipoService(
    IEquipoRepository equipoRepository,
    IEquipoQueryRepository equipoQueryRepository,
    IEquipoCommandRepository equipoCommandRepository,
    IAmbienteQueryRepository ambienteQueryRepository,
    IDependenciaQueryRepository dependenciaQueryRepository) : IEquipoService
{
    public async Task<IReadOnlyList<EquipoListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? dependenciaId = null,
        bool soloOperativos = false,
        CancellationToken cancellationToken = default)
    {
        var equipos = await equipoRepository.ListAsync(ambienteId, dependenciaId, soloOperativos, cancellationToken);
        return equipos.Select(ToListItemDto).ToList();
    }

    public async Task<EquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var equipo = await equipoQueryRepository.GetByIdAsync(id, cancellationToken);
        return equipo is null ? null : ToDetailDto(equipo);
    }

    public async Task<EquipoOperationResultDto> CreateAsync(
        CrearEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var refsError = await ValidarReferenciasAsync(request.AmbienteId, request.DependenciaId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var equipo = CrearEntidadDesdeRequest(Guid.NewGuid(), request);

        var validationError = equipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await equipoQueryRepository.ExistsByCodigoPatrimonialAsync(
                equipo.CodigoPatrimonial, cancellationToken: cancellationToken))
            return Fail("Ya existe un equipo con ese código patrimonial.");

        await equipoCommandRepository.AddAsync(equipo, cancellationToken);

        return new EquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Equipo creado correctamente.",
            EquipoId = equipo.Id
        };
    }

    public async Task<EquipoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await equipoQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Equipo no encontrado.");

        var refsError = await ValidarReferenciasAsync(request.AmbienteId, request.DependenciaId, cancellationToken);
        if (refsError is not null)
            return Fail(refsError);

        var equipo = CrearEntidadDesdeRequest(id, request);

        var validationError = equipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await equipoQueryRepository.ExistsByCodigoPatrimonialAsync(
                equipo.CodigoPatrimonial, id, cancellationToken))
            return Fail("Ya existe otro equipo con ese código patrimonial.");

        await equipoCommandRepository.UpdateAsync(equipo, cancellationToken);

        return new EquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Equipo actualizado correctamente.",
            EquipoId = id
        };
    }

    public async Task<EquipoOperationResultDto> SetEstadoAsync(
        Guid id,
        string estado,
        CancellationToken cancellationToken = default)
    {
        if (await equipoQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Equipo no encontrado.");

        var estadoNormalizado = Equipo.NormalizarEstado(estado);
        var estadoError = Equipo.ValidarEstadoValor(estadoNormalizado);
        if (estadoError is not null)
            return Fail(estadoError);

        await equipoCommandRepository.SetEstadoAsync(id, estadoNormalizado, cancellationToken);

        return new EquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Estado del equipo actualizado correctamente.",
            EquipoId = id
        };
    }

    private static Equipo CrearEntidadDesdeRequest(Guid id, CrearEquipoRequestDto request) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        DependenciaId = request.DependenciaId,
        CodigoPatrimonial = Equipo.NormalizarCodigoPatrimonial(request.CodigoPatrimonial),
        Serie = Equipo.NormalizarSerie(request.Serie),
        Nombre = Equipo.NormalizarNombre(request.Nombre),
        Tipo = Equipo.NormalizarTipo(request.Tipo),
        Estado = Equipo.NormalizarEstado(request.Estado)
    };

    private static Equipo CrearEntidadDesdeRequest(Guid id, ActualizarEquipoRequestDto request) => new()
    {
        Id = id,
        AmbienteId = request.AmbienteId,
        DependenciaId = request.DependenciaId,
        CodigoPatrimonial = Equipo.NormalizarCodigoPatrimonial(request.CodigoPatrimonial),
        Serie = Equipo.NormalizarSerie(request.Serie),
        Nombre = Equipo.NormalizarNombre(request.Nombre),
        Tipo = Equipo.NormalizarTipo(request.Tipo),
        Estado = Equipo.NormalizarEstado(request.Estado)
    };

    // Reglas de aplicación: padres existentes y activos (otros agregados por Guid).
    private async Task<string?> ValidarReferenciasAsync(
        Guid ambienteId,
        Guid dependenciaId,
        CancellationToken cancellationToken)
    {
        var ambiente = await ambienteQueryRepository.GetByIdAsync(ambienteId, cancellationToken);
        if (ambiente is null)
            return "El ambiente no existe.";

        if (ambiente.Estado != AmbienteEstados.Activo)
            return "El ambiente no está activo.";

        var dependencia = await dependenciaQueryRepository.GetByIdAsync(dependenciaId, cancellationToken);
        if (dependencia is null)
            return "La dependencia no existe.";

        if (!dependencia.Activo)
            return "La dependencia no está activa.";

        return null;
    }

    private static EquipoListItemDto ToListItemDto(Equipo e) => new()
    {
        Id = e.Id,
        AmbienteId = e.AmbienteId,
        DependenciaId = e.DependenciaId,
        CodigoPatrimonial = e.CodigoPatrimonial,
        Serie = e.Serie,
        Nombre = e.Nombre,
        Tipo = e.Tipo,
        Estado = e.Estado
    };

    private static EquipoDetailDto ToDetailDto(Equipo e) => new()
    {
        Id = e.Id,
        AmbienteId = e.AmbienteId,
        DependenciaId = e.DependenciaId,
        CodigoPatrimonial = e.CodigoPatrimonial,
        Serie = e.Serie,
        Nombre = e.Nombre,
        Tipo = e.Tipo,
        Estado = e.Estado
    };

    private static EquipoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
