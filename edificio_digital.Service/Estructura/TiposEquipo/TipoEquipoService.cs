using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Estructura.TiposEquipo;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Estructura.TiposEquipo;
using edificio_digital.Service.Auditoria;

namespace edificio_digital.Service.Estructura.TiposEquipo;

public class TipoEquipoService(
    ITipoEquipoRepository tipoEquipoRepository,
    ITipoEquipoQueryRepository tipoEquipoQueryRepository,
    ITipoEquipoCommandRepository tipoEquipoCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : ITipoEquipoService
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
        if (tipo is null)
            return null;

        return new TipoEquipoDetailDto
        {
            Id = tipo.Id,
            Codigo = tipo.Codigo,
            Nombre = tipo.Nombre,
            Trazabilidad = await AuditoriaTrazabilidadMapper.ToDtoAsync(tipo, usuarioQueryRepository, cancellationToken)
        };
    }

    public async Task<TipoEquipoOperationResultDto> CreateAsync(
        CrearTipoEquipoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var tipo = new TipoEquipo
        {
            Id = Guid.NewGuid(),
            Codigo = TipoEquipo.NormalizarCodigo(request.Codigo),
            Nombre = TipoEquipo.NormalizarNombre(request.Nombre)
        };
        RegistroAuditableAplicar.MarcarCreacion(tipo, auditoria);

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
        AuditoriaRegistroContexto? auditoria = null,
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
        RegistroAuditableAplicar.PreservarCreacion(tipo, existing);
        RegistroAuditableAplicar.MarcarModificacion(tipo, auditoria);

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

    private static TipoEquipoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
