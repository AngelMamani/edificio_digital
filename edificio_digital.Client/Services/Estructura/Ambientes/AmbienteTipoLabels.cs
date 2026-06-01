using edificio_digital.Models.Domain.Estructura.Ambientes;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public static class AmbienteTipoLabels
{
    public static string Mostrar(string tipo) => tipo switch
    {
        AmbienteTipos.Aula => "Aula",
        AmbienteTipos.Laboratorio => "Laboratorio",
        AmbienteTipos.Oficina => "Oficina",
        AmbienteTipos.Salon => "Salón",
        _ => tipo
    };
}
