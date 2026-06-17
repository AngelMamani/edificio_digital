using edificio_digital.Client.Ui;
using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Domain.Auditoria;
using edificio_digital.Models.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Auditoria.HistorialLogin;

namespace edificio_digital.Client.Services.Auditoria;

public sealed class AuditoriaListAdminService
{
    private readonly IAuditoriaApiClient _api;
    private readonly UiAlertService _alerts;
    private List<AuditoriaCatalogoCambioDto>? _catalogo;
    private List<BitacoraAuditoriaListItemDto>? _bitacora;
    private List<HistorialLoginListItemDto>? _historialLogin;
    private BitacoraAuditoriaDetailDto? _bitacoraDetalle;
    private HistorialLoginDetailDto? _loginDetalle;
    private Action? _onStateChanged;

    public AuditoriaListAdminService(IAuditoriaApiClient api, UiAlertService alerts)
    {
        _api = api;
        _alerts = alerts;
    }

    public string VistaActiva { get; private set; } = "catalogo";
    public string? FiltroTabla { get; set; }
    public bool? FiltroLoginExitoso { get; set; }

    public IReadOnlyList<AuditoriaCatalogoCambioDto>? Catalogo => _catalogo;
    public IReadOnlyList<BitacoraAuditoriaListItemDto>? Bitacora => _bitacora;
    public IReadOnlyList<HistorialLoginListItemDto>? HistorialLogin => _historialLogin;
    public BitacoraAuditoriaDetailDto? BitacoraDetalle => _bitacoraDetalle;
    public HistorialLoginDetailDto? LoginDetalle => _loginDetalle;

    public void Subscribe(Action onStateChanged) => _onStateChanged = onStateChanged;

    public async Task InitializeAsync() => await ReloadAsync();

    public async Task CambiarVistaAsync(string vista)
    {
        VistaActiva = vista;
        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        try
        {
            switch (VistaActiva)
            {
                case "login":
                    _historialLogin = (await _api.ListHistorialLoginAsync(FiltroLoginExitoso)).ToList();
                    _catalogo = null;
                    _bitacora = null;
                    break;
                case "bitacora":
                    _bitacora = (await _api.ListBitacoraAsync(AuditoriaTablas.Reservas)).ToList();
                    _catalogo = null;
                    _historialLogin = null;
                    break;
                default:
                    _catalogo = (await _api.ListCatalogoAsync()).ToList();
                    _bitacora = null;
                    _historialLogin = null;
                    break;
            }
        }
        catch
        {
            _catalogo = [];
            _bitacora = [];
            _historialLogin = [];
            await _alerts.ToastErrorAsync("No se pudo cargar la auditoría.");
        }

        NotifyStateChanged();
    }

    public async Task VerBitacoraAsync(Guid id)
    {
        try
        {
            _loginDetalle = null;
            _bitacoraDetalle = await _api.GetBitacoraByIdAsync(id);
            if (_bitacoraDetalle is null)
                await _alerts.ToastErrorAsync("Registro no encontrado.");
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el detalle.");
        }

        NotifyStateChanged();
    }

    public async Task VerLoginAsync(Guid id)
    {
        try
        {
            _bitacoraDetalle = null;
            _loginDetalle = await _api.GetHistorialLoginByIdAsync(id);
            if (_loginDetalle is null)
                await _alerts.ToastErrorAsync("Registro no encontrado.");
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el detalle.");
        }

        NotifyStateChanged();
    }

    public void CerrarDetalle()
    {
        _bitacoraDetalle = null;
        _loginDetalle = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();
}
