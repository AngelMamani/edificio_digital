using edificio_digital.Client.Services.Configuracion.Apariencia;
using edificio_digital.Models.Configuracion.Apariencia;
using Microsoft.JSInterop;

namespace edificio_digital.Client.Ui;

public sealed class ThemeService(IJSRuntime js, IConfiguracionAparienciaApiClient api)
{
    private bool _initialized;

    public UiThemeSettings Current { get; private set; } = UiThemeSettings.CreateDefault();

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        UiThemeSettings? loaded = null;

        try
        {
            var dto = await api.GetPublicAsync();
            if (dto is not null)
                loaded = FromDto(dto);
        }
        catch (JSException) { }
        catch (HttpRequestException) { }

        if (loaded is null)
        {
            try
            {
                loaded = await js.InvokeAsync<UiThemeSettings?>("EdTheme.load");
            }
            catch (JSException) { }
        }

        Current = loaded ?? UiThemeSettings.CreateDefault();

        try
        {
            await js.InvokeVoidAsync("EdTheme.apply", Current);
            await js.InvokeVoidAsync("EdTheme.save", Current);
        }
        catch (JSException) { }
    }

    public async Task PreviewAsync(UiThemeSettings settings)
    {
        Current = settings.Clone();
        await js.InvokeVoidAsync("EdTheme.apply", Current);
        Changed?.Invoke();
    }

    public async Task<(bool Success, string Message)> SaveAsync(UiThemeSettings settings)
    {
        var result = await api.GuardarAsync(ToRequest(settings));
        if (!result.IsSuccess)
            return (false, string.IsNullOrWhiteSpace(result.Message)
                ? "No se pudo guardar la apariencia."
                : result.Message);

        Current = result.Configuracion is not null
            ? FromDto(result.Configuracion)
            : settings.Clone();

        await js.InvokeVoidAsync("EdTheme.apply", Current);
        await js.InvokeVoidAsync("EdTheme.save", Current);
        Changed?.Invoke();
        return (true, result.Message);
    }

    public async Task<(bool Success, string Message)> ResetAsync()
    {
        var result = await api.RestablecerAsync();
        if (!result.IsSuccess)
            return (false, string.IsNullOrWhiteSpace(result.Message)
                ? "No se pudo restablecer la apariencia."
                : result.Message);

        Current = result.Configuracion is not null
            ? FromDto(result.Configuracion)
            : UiThemeSettings.CreateDefault();

        await js.InvokeVoidAsync("EdTheme.apply", Current);
        await js.InvokeVoidAsync("EdTheme.save", Current);
        Changed?.Invoke();
        return (true, result.Message);
    }

    private static GuardarConfiguracionAparienciaRequestDto ToRequest(UiThemeSettings s) => new()
    {
        DarkMode = s.DarkMode,
        ButtonPrimary = s.ButtonPrimary,
        ButtonHover = s.ButtonHover,
        TableHeaderBg = s.TableHeaderBg,
        TableHeaderText = s.TableHeaderText,
        TableRowStripe = s.TableRowStripe,
        TableRowHover = s.TableRowHover,
        SurfaceBg = s.SurfaceBg
    };

    private static UiThemeSettings FromDto(ConfiguracionAparienciaDto dto) => new()
    {
        DarkMode = dto.DarkMode,
        ButtonPrimary = dto.ButtonPrimary,
        ButtonHover = dto.ButtonHover,
        TableHeaderBg = dto.TableHeaderBg,
        TableHeaderText = dto.TableHeaderText,
        TableRowStripe = dto.TableRowStripe,
        TableRowHover = dto.TableRowHover,
        SurfaceBg = dto.SurfaceBg
    };
}
