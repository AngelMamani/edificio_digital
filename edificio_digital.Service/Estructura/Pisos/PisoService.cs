using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Estructura.Edificios;
using DomainEdificio = edificio_digital.Models.Domain.Estructura.Edificios.Edificio;
using edificio_digital.Models.Domain.Estructura.Pisos;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Estructura.Pisos;
using edificio_digital.Service.Auditoria;

namespace edificio_digital.Service.Estructura.Pisos;

// Casos de uso de Pisos: valida edificio activo, unicidad de número por edificio y delega a puertos.
public class PisoService(
    IPisoRepository pisoRepository,
    IPisoQueryRepository pisoQueryRepository,
    IPisoCommandRepository pisoCommandRepository,
    IEdificioQueryRepository edificioQueryRepository,
    IEdificioCommandRepository edificioCommandRepository,
    IUsuarioQueryRepository usuarioQueryRepository) : IPisoService
{
    // Lista pisos y mapea a DTO de fila.
    public async Task<IReadOnlyList<PisoListItemDto>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var pisos = await pisoRepository.ListAsync(edificioId, soloActivos, cancellationToken);
        var pisoIdsConAmbientes = await pisoQueryRepository.GetPisoIdsConAmbientesAsync(cancellationToken);
        return pisos.Select(p => ToListItemDto(p, pisoIdsConAmbientes.Contains(p.Id))).ToList();
    }

    // Detalle por id.
    public async Task<PisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var piso = await pisoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (piso is null)
            return null;

        return new PisoDetailDto
        {
            Id = piso.Id,
            EdificioId = piso.EdificioId,
            Numero = piso.Numero,
            Nombre = piso.Nombre,
            Activo = piso.Activo,
            Trazabilidad = await AuditoriaTrazabilidadMapper.ToDtoAsync(piso, usuarioQueryRepository, cancellationToken)
        };
    }

    // Alta de piso con validación de edificio y número único en el edificio.
    public async Task<PisoOperationResultDto> CreateAsync(
        CrearPisoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var edificioError = await ValidarEdificioActivoAsync(request.EdificioId, cancellationToken);
        if (edificioError is not null)
            return Fail(edificioError);

        var piso = new Piso
        {
            Id = Guid.NewGuid(),
            EdificioId = request.EdificioId,
            Numero = request.Numero,
            Nombre = Piso.NormalizarNombre(request.Nombre),
            Activo = request.Activo
        };
        RegistroAuditableAplicar.MarcarCreacion(piso, auditoria);

        var validationError = piso.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await pisoQueryRepository.ExistsByNumeroEnEdificioAsync(
                piso.EdificioId, piso.Numero, cancellationToken: cancellationToken))
            return Fail("Ya existe un piso con ese número en el edificio seleccionado.");

        await pisoCommandRepository.AddAsync(piso, cancellationToken);

        return new PisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Piso creado correctamente.",
            PisoId = piso.Id
        };
    }

    // Actualización de piso existente.
    public async Task<PisoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPisoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await pisoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Piso no encontrado.");

        var edificioError = await ValidarEdificioActivoAsync(request.EdificioId, cancellationToken);
        if (edificioError is not null)
            return Fail(edificioError);

        var piso = new Piso
        {
            Id = id,
            EdificioId = request.EdificioId,
            Numero = request.Numero,
            Nombre = Piso.NormalizarNombre(request.Nombre),
            Activo = request.Activo
        };
        RegistroAuditableAplicar.PreservarCreacion(piso, existing);
        RegistroAuditableAplicar.MarcarModificacion(piso, auditoria);

        var validationError = piso.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await pisoQueryRepository.ExistsByNumeroEnEdificioAsync(
                piso.EdificioId, piso.Numero, id, cancellationToken))
            return Fail("Ya existe otro piso con ese número en el edificio seleccionado.");

        await pisoCommandRepository.UpdateAsync(piso, cancellationToken);

        return new PisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Piso actualizado correctamente.",
            PisoId = id
        };
    }

    // Cambia solo el flag activo.
    public async Task<PisoOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await pisoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Piso no encontrado.");

        var piso = new Piso
        {
            Id = id,
            EdificioId = existing.EdificioId,
            Numero = existing.Numero,
            Nombre = existing.Nombre,
            Activo = activo
        };
        RegistroAuditableAplicar.PreservarCreacion(piso, existing);
        RegistroAuditableAplicar.MarcarModificacion(piso, auditoria);

        await pisoCommandRepository.UpdateAsync(piso, cancellationToken);

        return new PisoOperationResultDto
        {
            IsSuccess = true,
            Message = activo ? "Piso activado correctamente." : "Piso desactivado correctamente.",
            PisoId = id
        };
    }

    public async Task<PisoOperationResultDto> EnsurePisosForEdificioAsync(
        Guid edificioId,
        int totalPisos,
        CancellationToken cancellationToken = default)
    {
        var edificioError = await ValidarEdificioActivoAsync(edificioId, cancellationToken);
        if (edificioError is not null)
            return Fail(edificioError);

        if (totalPisos < DomainEdificio.TotalPisosMinimo || totalPisos > DomainEdificio.TotalPisosMaximo)
            return Fail($"El total de pisos debe estar entre {DomainEdificio.TotalPisosMinimo} y {DomainEdificio.TotalPisosMaximo}.");

        var existentes = await pisoRepository.ListAsync(edificioId, soloActivos: false, cancellationToken);
        var porNumero = existentes.ToDictionary(p => p.Numero);
        var creados = 0;

        for (var numero = 1; numero <= totalPisos; numero++)
        {
            if (porNumero.TryGetValue(numero, out var existente))
            {
                if (!existente.Activo)
                {
                    existente.Activo = true;
                    await pisoCommandRepository.UpdateAsync(existente, cancellationToken);
                }

                continue;
            }

            var piso = new Piso
            {
                Id = Guid.NewGuid(),
                EdificioId = edificioId,
                Numero = numero,
                Activo = true
            };

            await pisoCommandRepository.AddAsync(piso, cancellationToken);
            creados++;
        }

        return new PisoOperationResultDto
        {
            IsSuccess = true,
            Message = creados > 0
                ? $"Pisos listos (1–{totalPisos}). Se crearon {creados} nuevo(s)."
                : $"Pisos listos (1–{totalPisos})."
        };
    }

    public async Task<PisoOperationResultDto> SincronizarPisosAsync(
        SincronizarPisosRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.EdificioId == Guid.Empty)
            return Fail("El edificio es obligatorio.");

        await edificioCommandRepository.SetTotalPisosAsync(request.EdificioId, request.TotalPisos, cancellationToken);
        return await EnsurePisosForEdificioAsync(request.EdificioId, request.TotalPisos, cancellationToken);
    }

    public async Task<PisoOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await pisoQueryRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Fail("Piso no encontrado.");

        if (await pisoQueryRepository.TieneAmbientesEnPisoAsync(id, cancellationToken))
            return Fail("No se puede eliminar el piso: tiene ambientes registrados. Elimine los ambientes primero.");

        try
        {
            await pisoCommandRepository.DeleteAsync(id, cancellationToken);
        }
        catch (PisoConReferenciasException)
        {
            return Fail("No se puede eliminar: el piso tiene referencias asociadas. Elimine o reasigne esos registros primero.");
        }

        return new PisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Piso eliminado permanentemente de la base de datos.",
            PisoId = id
        };
    }

    // El edificio debe existir y estar activo para asignar o mover un piso.
    private async Task<string?> ValidarEdificioActivoAsync(Guid edificioId, CancellationToken cancellationToken)
    {
        var edificio = await edificioQueryRepository.GetByIdAsync(edificioId, cancellationToken);
        if (edificio is null)
            return "El edificio seleccionado no existe.";

        if (!edificio.Activo)
            return "El edificio seleccionado no está activo.";

        return null;
    }

    // DTO listado.
    private static PisoListItemDto ToListItemDto(Piso p, bool tieneAmbientes) => new()
    {
        Id = p.Id,
        EdificioId = p.EdificioId,
        Numero = p.Numero,
        Nombre = p.Nombre,
        Activo = p.Activo,
        TieneAmbientes = tieneAmbientes
    };

    // Operación fallida con mensaje.
    private static PisoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
