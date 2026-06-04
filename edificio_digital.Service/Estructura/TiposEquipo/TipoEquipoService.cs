using edificio_digital.Models.Domain.Estructura.TiposEquipo;
using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Service.Estructura.TiposEquipo;

public class TipoEquipoService(
    ITipoEquipoRepository tipoEquipoRepository,
    ITipoEquipoQueryRepository tipoEquipoQueryRepository,
    ITipoEquipoCommandRepository tipoEquipoCommandRepository) : ITipoEquipoService
{
    public async Task<IReadOnlyList<TipoEquipoListItemDto>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var tipos = await tipoEquipoRepository.ListAsync(cancellationToken);
        var enUso = new HashSet<Guid>();

        foreach (var t in tipos)
        {
            if (await tipoEquipoQueryRepository.TieneAmbientesConTipoAsync(t.Id, cancellationToken))
                enUso.Add(t.Id);
        }

        return tipos.Select(t => ToListItemDto(t, enUso.Contains(t.Id))).ToList();
    }

    public async Task<TipoEquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tipo = await tipoEquipoQueryRepository.GetByIdAsync(id, cancellationToken);
        return tipo is null ? null : ToDetailDto(tipo);
    }

    public async Task<TipoEquipoOperationResultDto> CreateAsync(
        CrearTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var tipo = new TipoEquipo
        {
            Id = Guid.NewGuid(),
            Codigo = TipoEquipo.NormalizarCodigo(request.Codigo),
            Nombre = TipoEquipo.NormalizarNombre(request.Nombre)
        };

        var validationError = tipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await tipoEquipoQueryRepository.ExistsByCodigoAsync(tipo.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un tipo de equipo con ese código.");

        if (await tipoEquipoQueryRepository.ExistsByNombreAsync(tipo.Nombre, cancellationToken: cancellationToken))
            return Fail("Ya existe un tipo de equipo con ese nombre.");

        await tipoEquipoCommandRepository.AddAsync(tipo, cancellationToken);

        return new TipoEquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de equipo creado correctamente.",
            TipoEquipoId = tipo.Id
        };
    }

    public async Task<TipoEquipoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await tipoEquipoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Tipo de equipo no encontrado.");

        var codigoNuevo = TipoEquipo.NormalizarCodigo(request.Codigo);
        var nombreNuevo = TipoEquipo.NormalizarNombre(request.Nombre);

        if (!string.Equals(existing.Codigo, codigoNuevo, StringComparison.OrdinalIgnoreCase)
            && await tipoEquipoQueryRepository.ExistsByCodigoAsync(codigoNuevo, id, cancellationToken))
            return Fail("Ya existe otro tipo con ese código.");

        if (!string.Equals(
                TipoEquipo.NormalizarNombreComparacion(existing.Nombre),
                TipoEquipo.NormalizarNombreComparacion(nombreNuevo),
                StringComparison.Ordinal)
            && await tipoEquipoQueryRepository.ExistsByNombreAsync(nombreNuevo, id, cancellationToken))
            return Fail("Ya existe otro tipo con ese nombre.");

        var tipo = new TipoEquipo
        {
            Id = id,
            Codigo = codigoNuevo,
            Nombre = nombreNuevo
        };

        var validationError = tipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await tipoEquipoCommandRepository.UpdateAsync(tipo, cancellationToken);

        return new TipoEquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de equipo actualizado correctamente.",
            TipoEquipoId = id
        };
    }

    public async Task<TipoEquipoOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await tipoEquipoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Tipo de equipo no encontrado.");

        if (await tipoEquipoQueryRepository.TieneAmbientesConTipoAsync(id, cancellationToken))
            return Fail("No se puede eliminar: hay ambientes con este equipamiento.");

        try
        {
            await tipoEquipoCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (TipoEquipoConReferenciasException)
        {
            return Fail("No se puede eliminar: el tipo tiene referencias asociadas.");
        }

        return new TipoEquipoOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de equipo eliminado permanentemente.",
            TipoEquipoId = id
        };
    }

    private static TipoEquipoListItemDto ToListItemDto(TipoEquipo t, bool enUso) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre,
        TieneAmbientes = enUso
    };

    private static TipoEquipoDetailDto ToDetailDto(TipoEquipo t) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre
    };

    private static TipoEquipoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
