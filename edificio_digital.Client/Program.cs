using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using edificio_digital.Client.Auth;
using edificio_digital.Client.Services.Estructura.Ambientes;
using edificio_digital.Client.Services.Estructura.Dependencias;
using edificio_digital.Client.Services.Estructura.Edificios;
using edificio_digital.Client.Services.Estructura.Pisos;
using edificio_digital.Client.Services.Estructura.Sedes;
using edificio_digital.Client.Services.Estructura.TiposAmbiente;
using edificio_digital.Client.Services.Estructura.TiposEquipo;
using edificio_digital.Client.Services.Auditoria;
using edificio_digital.Client.Services.Configuracion.Apariencia;
using edificio_digital.Client.Services.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;
using edificio_digital.Client.Services.Disponibilidad.HorarioReserva;
using edificio_digital.Client.Services.Reservas;
using edificio_digital.Client.Services.Usuarios;
using edificio_digital.Client.Ui;
using Microsoft.Extensions.Logging;
using Core = edificio_digital.Models.Common.AppConstants;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

builder.Services.AddScoped<TokenStorage>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthSession>();
builder.Services.AddScoped<UiAlertService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<SedeListRefreshNotifier>();
builder.Services.AddScoped<ISedeApiClient, SedeApiClient>();
builder.Services.AddScoped<SedeListAdminService>();
builder.Services.AddScoped<EdificioListRefreshNotifier>();
builder.Services.AddScoped<IEdificioApiClient, EdificioApiClient>();
builder.Services.AddScoped<EdificioListAdminService>();
builder.Services.AddScoped<PisoListRefreshNotifier>();
builder.Services.AddScoped<IPisoApiClient, PisoApiClient>();
builder.Services.AddScoped<PisoListAdminService>();
builder.Services.AddScoped<DependenciaListRefreshNotifier>();
builder.Services.AddScoped<IDependenciaApiClient, DependenciaApiClient>();
builder.Services.AddScoped<DependenciaListAdminService>();
builder.Services.AddScoped<TipoAmbienteListRefreshNotifier>();
builder.Services.AddScoped<ITipoAmbienteApiClient, TipoAmbienteApiClient>();
builder.Services.AddScoped<TipoAmbienteListAdminService>();
builder.Services.AddScoped<TipoEquipoListRefreshNotifier>();
builder.Services.AddScoped<ITipoEquipoApiClient, TipoEquipoApiClient>();
builder.Services.AddScoped<TipoEquipoListAdminService>();
builder.Services.AddScoped<AmbienteListRefreshNotifier>();
builder.Services.AddScoped<IAmbienteApiClient, AmbienteApiClient>();
builder.Services.AddScoped<AmbienteListAdminService>();
builder.Services.AddScoped<UsuarioListRefreshNotifier>();
builder.Services.AddScoped<IUsuarioApiClient, UsuarioApiClient>();
builder.Services.AddScoped<UsuarioListAdminService>();
builder.Services.AddScoped<IReservaApiClient, ReservaApiClient>();
builder.Services.AddScoped<ReservaListAdminService>();
builder.Services.AddScoped<SolicitanteReservaListService>();
builder.Services.AddScoped<IAuditoriaApiClient, AuditoriaApiClient>();
builder.Services.AddScoped<AuditoriaListAdminService>();
builder.Services.AddScoped<IConfiguracionAparienciaApiClient, ConfiguracionAparienciaApiClient>();
builder.Services.AddScoped<IFranjaHorariaApiClient, FranjaHorariaApiClient>();
builder.Services.AddScoped<FranjaHorariaListRefreshNotifier>();
builder.Services.AddScoped<FranjaHorariaListAdminService>();
builder.Services.AddScoped<IHorarioReservaApiClient, HorarioReservaApiClient>();
builder.Services.AddScoped<IDisponibilidadAmbienteApiClient, DisponibilidadAmbienteApiClient>();
builder.Services.AddScoped<DisponibilidadAmbienteHorarioAdminService>();

builder.Services.AddTransient<AuthorizationMessageHandler>();

builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
}).AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("api"));

builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy(Core.Policies.AdminOnly,
        p => p.RequireRole(Core.Roles.SuperAdmin, Core.Roles.Admin));
    options.AddPolicy(Core.Policies.SuperAdminOnly,
        p => p.RequireRole(Core.Roles.SuperAdmin));
    options.AddPolicy(Core.Policies.SolicitanteOnly,
        p => p.RequireRole(Core.Roles.Solicitante));
});
builder.Services.AddCascadingAuthenticationState();

await builder.Build().RunAsync();
