using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Common;
using edificio_digital.Models.Domain.Usuarios;

namespace edificio_digital.Service.Auditoria;

public static class AuditoriaTrazabilidadMapper
{
    public static async Task<AuditoriaTrazabilidadDto> ToDtoAsync(
        IRegistroAuditable registro,
        IUsuarioQueryRepository usuarioQueryRepository,
        CancellationToken cancellationToken = default)
    {
        var creadoNombre = await ResolverNombreAsync(registro.CreadoPorUsuarioId, usuarioQueryRepository, cancellationToken);
        var modificadoNombre = await ResolverNombreAsync(registro.ModificadoPorUsuarioId, usuarioQueryRepository, cancellationToken);

        return new AuditoriaTrazabilidadDto
        {
            CreadoEn = registro.CreadoEn,
            CreadoPorUsuarioId = registro.CreadoPorUsuarioId,
            CreadoPorNombre = creadoNombre,
            ModificadoEn = registro.ModificadoEn,
            ModificadoPorUsuarioId = registro.ModificadoPorUsuarioId,
            ModificadoPorNombre = modificadoNombre
        };
    }

    private static async Task<string?> ResolverNombreAsync(
        Guid? usuarioId,
        IUsuarioQueryRepository usuarioQueryRepository,
        CancellationToken cancellationToken)
    {
        if (!usuarioId.HasValue)
            return null;

        var usuario = await usuarioQueryRepository.GetByIdAsync(usuarioId.Value, cancellationToken);
        return usuario?.NombreCompleto;
    }
}
