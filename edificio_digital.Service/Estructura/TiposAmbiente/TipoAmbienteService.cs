using edificio_digital.Models.Domain.Estructura.TiposAmbiente;
using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Service.Estructura.TiposAmbiente;

public class TipoAmbienteService(
    ITipoAmbienteRepository tipoAmbienteRepository,
    ITipoAmbienteQueryRepository tipoAmbienteQueryRepository,
    ITipoAmbienteCommandRepository tipoAmbienteCommandRepository) : ITipoAmbienteService
{
    public async Task<IReadOnlyList<TipoAmbienteListItemDto>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var tipos = await tipoAmbienteRepository.ListAsync(cancellationToken);
        var conAmbientes = new HashSet<string>();

        foreach (var t in tipos)
        {
            if (await tipoAmbienteQueryRepository.TieneAmbientesConCodigoAsync(t.Codigo, cancellationToken))
                conAmbientes.Add(t.Codigo);
        }

        return tipos.Select(t => ToListItemDto(t, conAmbientes.Contains(t.Codigo))).ToList();
    }

    public async Task<TipoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tipo = await tipoAmbienteQueryRepository.GetByIdAsync(id, cancellationToken);
        return tipo is null ? null : ToDetailDto(tipo);
    }

    public async Task<TipoAmbienteOperationResultDto> CreateAsync(
        CrearTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var tipo = new TipoAmbiente
        {
            Id = Guid.NewGuid(),
            Codigo = TipoAmbiente.NormalizarCodigo(request.Codigo),
            Nombre = TipoAmbiente.NormalizarNombre(request.Nombre)
        };

        var validationError = tipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await tipoAmbienteQueryRepository.ExistsByCodigoAsync(tipo.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un tipo de ambiente con ese código.");

        if (await tipoAmbienteQueryRepository.ExistsByNombreAsync(tipo.Nombre, cancellationToken: cancellationToken))
            return Fail("Ya existe un tipo de ambiente con ese nombre.");

        await tipoAmbienteCommandRepository.AddAsync(tipo, cancellationToken);

        return new TipoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de ambiente creado correctamente.",
            TipoAmbienteId = tipo.Id
        };
    }

    public async Task<TipoAmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await tipoAmbienteQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Tipo de ambiente no encontrado.");

        var codigoNuevo = TipoAmbiente.NormalizarCodigo(request.Codigo);
        var nombreNuevo = TipoAmbiente.NormalizarNombre(request.Nombre);

        if (!string.Equals(existing.Codigo, codigoNuevo, StringComparison.OrdinalIgnoreCase))
        {
            if (await tipoAmbienteQueryRepository.TieneAmbientesConCodigoAsync(existing.Codigo, cancellationToken))
                return Fail("No se puede cambiar el código: hay ambientes que usan este tipo.");

            if (await tipoAmbienteQueryRepository.ExistsByCodigoAsync(codigoNuevo, id, cancellationToken))
                return Fail("Ya existe otro tipo con ese código.");
        }

        if (!string.Equals(
                TipoAmbiente.NormalizarNombreComparacion(existing.Nombre),
                TipoAmbiente.NormalizarNombreComparacion(nombreNuevo),
                StringComparison.Ordinal)
            && await tipoAmbienteQueryRepository.ExistsByNombreAsync(nombreNuevo, id, cancellationToken))
            return Fail("Ya existe otro tipo con ese nombre.");

        var tipo = new TipoAmbiente
        {
            Id = id,
            Codigo = codigoNuevo,
            Nombre = nombreNuevo
        };

        var validationError = tipo.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        await tipoAmbienteCommandRepository.UpdateAsync(tipo, cancellationToken);

        return new TipoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de ambiente actualizado correctamente.",
            TipoAmbienteId = id
        };
    }

    public async Task<TipoAmbienteOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await tipoAmbienteQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Tipo de ambiente no encontrado.");

        if (await tipoAmbienteQueryRepository.TieneAmbientesConCodigoAsync(existing.Codigo, cancellationToken))
            return Fail("No se puede eliminar: hay ambientes con este tipo. Reasigne o elimine esos ambientes primero.");

        try
        {
            await tipoAmbienteCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (TipoAmbienteConReferenciasException)
        {
            return Fail("No se puede eliminar: el tipo tiene referencias asociadas.");
        }

        return new TipoAmbienteOperationResultDto
        {
            IsSuccess = true,
            Message = "Tipo de ambiente eliminado permanentemente.",
            TipoAmbienteId = id
        };
    }

    private static TipoAmbienteListItemDto ToListItemDto(TipoAmbiente t, bool tieneAmbientes) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre,
        TieneAmbientes = tieneAmbientes
    };

    private static TipoAmbienteDetailDto ToDetailDto(TipoAmbiente t) => new()
    {
        Id = t.Id,
        Codigo = t.Codigo,
        Nombre = t.Nombre
    };

    private static TipoAmbienteOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
