using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using edificio_digital.Client.Auth;
using edificio_digital.Models.Common;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<TokenStorage>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthSession>();

builder.Services.AddTransient<AuthorizationMessageHandler>();

builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
}).AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("api"));

builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy(AppConstants.Policies.AdminOnly, p => p.RequireRole(AppConstants.Roles.Admin));
    options.AddPolicy(AppConstants.Policies.SolicitanteOnly, p => p.RequireRole(AppConstants.Roles.Solicitante));
});
builder.Services.AddCascadingAuthenticationState();

await builder.Build().RunAsync();
