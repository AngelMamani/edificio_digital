using edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;
using edificio_digital.Client.Services.Disponibilidad.HorarioReserva;
using edificio_digital.Client.Services.Estructura.Ambientes;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Disponibilidad.HorarioReserva;
using edificio_digital.Models.Domain.Estructura.Ambientes;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Client.Services.Disponibilidad.DisponibilidadesAmbiente;

public sealed class DisponibilidadAmbienteHorarioAdminService
{
    private readonly IDisponibilidadAmbienteApiClient _disponibilidadApi;
    private readonly IFranjaHorariaApiClient _franjaApi;
    private readonly IAmbienteApiClient _ambienteApi;
    private readonly IHorarioReservaApiClient _horarioApi;
    private readonly UiAlertService _alerts;

    public DisponibilidadAmbienteHorarioAdminService(
        IDisponibilidadAmbienteApiClient disponibilidadApi,
        IFranjaHorariaApiClient franjaApi,
        IAmbienteApiClient ambienteApi,
        IHorarioReservaApiClient horarioApi,
        UiAlertService alerts)
    {
        _disponibilidadApi = disponibilidadApi;
        _franjaApi = franjaApi;
        _ambienteApi = ambienteApi;
        _horarioApi = horarioApi;
        _alerts = alerts;
    }

    public Guid AmbienteId { get; private set; }
    public AmbienteDetailDto? Ambiente { get; private set; }
    public IReadOnlyList<DisponibilidadAmbienteListItemDto>? Disponibilidades { get; private set; }
    public IReadOnlyList<FranjaHorariaListItemDto>? FranjasCatalogo { get; private set; }
    public HorarioReservaConsultaDto? VistaPrevia { get; private set; }
    public bool Cargando { get; private set; }
    public bool Guardando { get; private set; }
    public bool NoEncontrado { get; private set; }

    public DateOnly FechaVistaPrevia { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public Guid FranjaSeleccionadaId { get; set; }
    public DateOnly VigenciaDesde { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? VigenciaHasta { get; set; }
    public bool DisponibleAlCrear { get; set; } = true;

    public Guid? EdicionId { get; private set; }

    public bool EsReservable =>
        Ambiente is not null
        && Ambiente.Publicable
        && Ambiente.Estado == AmbienteEstados.Activo;

    public IEnumerable<FranjaHorariaListItemDto> FranjasParaAgregar =>
        FranjasCatalogo?.Where(f =>
            Disponibilidades?.All(d => d.FranjaHorariaId != f.Id) != false) ?? [];

    public async Task InitializeAsync(Guid ambienteId)
    {
        AmbienteId = ambienteId;
        Cargando = true;
        NoEncontrado = false;
        NotifyStateChanged();

        try
        {
            Ambiente = await _ambienteApi.GetByIdAsync(ambienteId);
            if (Ambiente is null)
            {
                NoEncontrado = true;
                return;
            }

            await ReloadAsync();
        }
        finally
        {
            Cargando = false;
            NotifyStateChanged();
        }
    }

    public async Task ReloadAsync()
    {
        Disponibilidades = await _disponibilidadApi.ListAsync(AmbienteId);
        FranjasCatalogo = await _franjaApi.ListAsync();
        await ConsultarVistaPreviaAsync();
        NotifyStateChanged();
    }

    public async Task ConsultarVistaPreviaAsync()
    {
        if (AmbienteId == Guid.Empty)
            return;

        VistaPrevia = await _horarioApi.ConsultarAdminAsync(AmbienteId, FechaVistaPrevia);
        NotifyStateChanged();
    }

    public void IniciarEdicion(DisponibilidadAmbienteListItemDto item)
    {
        EdicionId = item.Id;
        FranjaSeleccionadaId = item.FranjaHorariaId;
        VigenciaDesde = item.VigenciaDesde;
        VigenciaHasta = item.VigenciaHasta;
        DisponibleAlCrear = item.Disponible;
        NotifyStateChanged();
    }

    public void CancelarEdicion()
    {
        EdicionId = null;
        FranjaSeleccionadaId = Guid.Empty;
        VigenciaDesde = DateOnly.FromDateTime(DateTime.Today);
        VigenciaHasta = null;
        DisponibleAlCrear = true;
        NotifyStateChanged();
    }

    public async Task<bool> GuardarAsync()
    {
        if (FranjaSeleccionadaId == Guid.Empty)
        {
            await _alerts.ToastErrorAsync("Selecciona una franja horaria.");
            return false;
        }

        Guardando = true;
        NotifyStateChanged();

        try
        {
            DisponibilidadAmbienteApiResult result;
            if (EdicionId is Guid id)
            {
                result = await _disponibilidadApi.UpdateAsync(id, new ActualizarDisponibilidadAmbienteRequestDto
                {
                    AmbienteId = AmbienteId,
                    FranjaHorariaId = FranjaSeleccionadaId,
                    VigenciaDesde = VigenciaDesde,
                    VigenciaHasta = VigenciaHasta,
                    Disponible = DisponibleAlCrear
                });
            }
            else
            {
                result = await _disponibilidadApi.CreateAsync(new CrearDisponibilidadAmbienteRequestDto
                {
                    AmbienteId = AmbienteId,
                    FranjaHorariaId = FranjaSeleccionadaId,
                    VigenciaDesde = VigenciaDesde,
                    VigenciaHasta = VigenciaHasta,
                    Disponible = DisponibleAlCrear
                });
            }

            if (!result.IsSuccess)
            {
                await _alerts.ToastErrorAsync(result.Message);
                return false;
            }

            await _alerts.ToastSuccessAsync(EdicionId is null ? "Franja vinculada." : "Disponibilidad actualizada.");
            CancelarEdicion();
            await ReloadAsync();
            return true;
        }
        finally
        {
            Guardando = false;
            NotifyStateChanged();
        }
    }

    public async Task ToggleDisponibleAsync(DisponibilidadAmbienteListItemDto item)
    {
        var result = await _disponibilidadApi.SetDisponibleAsync(item.Id, !item.Disponible);
        if (!result.IsSuccess)
        {
            await _alerts.ToastErrorAsync(result.Message);
            return;
        }

        await _alerts.ToastSuccessAsync(item.Disponible ? "Franja desactivada." : "Franja activada.");
        await ReloadAsync();
    }

    public async Task VincularCatalogoAsync()
    {
        Guardando = true;
        NotifyStateChanged();

        try
        {
            var result = await _disponibilidadApi.VincularFranjasCatalogoAsync(AmbienteId);
            if (!result.IsSuccess)
            {
                await _alerts.ToastErrorAsync(result.Message);
                return;
            }

            await _alerts.ToastSuccessAsync(result.Message);
            await ReloadAsync();
        }
        finally
        {
            Guardando = false;
            NotifyStateChanged();
        }
    }

    public static string EtiquetaFranja(DisponibilidadAmbienteListItemDto item) =>
        item.DiaSemana is int dia && item.HoraInicio is TimeOnly ini && item.HoraFin is TimeOnly fin
            ? $"{FranjaHorariaDisplayLabels.Dia(dia)} · {FranjaHorariaDisplayLabels.Horario(ini, fin)}"
            : "Franja sin datos";

    private Action? _onStateChanged;

    public void Subscribe(Action onStateChanged) => _onStateChanged = onStateChanged;

    private void NotifyStateChanged() => _onStateChanged?.Invoke();
}
