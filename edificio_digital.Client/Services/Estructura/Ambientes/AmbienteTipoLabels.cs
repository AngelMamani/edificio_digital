namespace edificio_digital.Client.Services.Estructura.Ambientes;

public static class AmbienteTipoLabels
{
    public static string Mostrar(string tipo, IReadOnlyDictionary<string, string>? nombresPorCodigo = null)
    {
        var codigo = tipo.Trim().ToUpperInvariant();
        if (nombresPorCodigo is not null &&
            nombresPorCodigo.TryGetValue(codigo, out var nombre) &&
            !string.IsNullOrWhiteSpace(nombre))
            return nombre;

        return codigo;
    }
}
