namespace edificio_digital.Client.Navigation;

public static class NavigationQuery
{
    public const string AmbienteParam = "ambiente";

    public static bool TryGetAmbienteId(Microsoft.AspNetCore.Components.NavigationManager nav, out Guid ambienteId)
    {
        ambienteId = Guid.Empty;
        var uri = nav.ToAbsoluteUri(nav.Uri);
        if (!TryGetValue(uri.Query, AmbienteParam, out var raw))
            return false;

        return Guid.TryParse(raw, out ambienteId) && ambienteId != Guid.Empty;
    }

    public static bool TryGetValue(string query, string key, out string value)
    {
        value = string.Empty;
        if (string.IsNullOrEmpty(query))
            return false;

        foreach (var part in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            if (pair.Length != 2)
                continue;

            if (!string.Equals(Uri.UnescapeDataString(pair[0]), key, StringComparison.OrdinalIgnoreCase))
                continue;

            value = Uri.UnescapeDataString(pair[1]);
            return true;
        }

        return false;
    }
}
