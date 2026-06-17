using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Domain.Common;

public static class RegistroAuditableAplicar
{
    public static void MarcarCreacion(IRegistroAuditable registro, AuditoriaRegistroContexto? contexto)
    {
        var ahora = DateTime.UtcNow;
        registro.CreadoEn = ahora;
        registro.CreadoPorUsuarioId = contexto?.ActorUsuarioId;
        registro.ModificadoEn = ahora;
        registro.ModificadoPorUsuarioId = contexto?.ActorUsuarioId;
    }

    public static void MarcarModificacion(IRegistroAuditable registro, AuditoriaRegistroContexto? contexto)
    {
        registro.ModificadoEn = DateTime.UtcNow;
        registro.ModificadoPorUsuarioId = contexto?.ActorUsuarioId;
    }

    public static void PreservarCreacion(IRegistroAuditable destino, IRegistroAuditable origen)
    {
        destino.CreadoEn = origen.CreadoEn;
        destino.CreadoPorUsuarioId = origen.CreadoPorUsuarioId;
    }
}
