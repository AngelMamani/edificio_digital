using edificio_digital.Models.Domain.Estructura.Dependencias;

namespace edificio_digital.Client.Services.Estructura.Dependencias;

public static class DependenciaTipoLabels
{
    public static string Mostrar(string tipo) => tipo switch
    {
        DependenciaTipos.Facultad => "Facultad",
        DependenciaTipos.AreaAdministrativa => "Área administrativa",
        _ => tipo
    };
}
