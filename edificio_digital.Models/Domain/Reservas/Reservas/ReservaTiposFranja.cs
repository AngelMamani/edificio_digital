namespace edificio_digital.Models.Domain.Reservas.Reservas;

public static class ReservaTiposFranja
{
    public const string HorarioEspecifico = "HORARIO_ESPECIFICO";
    public const string TodoElDia = "TODO_EL_DIA";

    public static bool EsValido(string tipoFranja) =>
        tipoFranja is HorarioEspecifico or TodoElDia;
}
