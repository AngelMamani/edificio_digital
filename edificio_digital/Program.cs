using System.Text;
using edificio_digital.Components;
using edificio_digital.Entity.Auth;
using edificio_digital.Entity.Data;
using edificio_digital.Models.Common;
using edificio_digital.Models.Domain.Auth;
using edificio_digital.Service.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Service.Usuarios;
using edificio_digital.Entity.Usuarios;
using edificio_digital.Entity.Estructura;
using edificio_digital.Entity.Seguridad;
using edificio_digital.Entity.Recursos;
using edificio_digital.Entity.Disponibilidad;
using edificio_digital.Entity.Reservas;
using edificio_digital.Entity.Auditoria;
using edificio_digital.Entity.Configuracion;
using edificio_digital.Service.Estructura;
using edificio_digital.Service.Seguridad;
using edificio_digital.Service.Recursos;
using edificio_digital.Service.Disponibilidad;
using edificio_digital.Service.Reservas;
using edificio_digital.Service.Auditoria;
using edificio_digital.Service.Configuracion;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<IAuthRepository, PostgreSqlAuthRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, PostgreSqlRefreshTokenRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<PostgreSqlUsuarioRepository>();
builder.Services.AddScoped<IUsuarioRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRepository>());
builder.Services.AddScoped<IUsuarioQueryRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRepository>());
builder.Services.AddScoped<IUsuarioCommandRepository>(sp => sp.GetRequiredService<PostgreSqlUsuarioRepository>());
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Infrastructure + Application · Estructura (repos PostgreSQL + casos de uso).
builder.Services.AddEstructuraRepositories();
builder.Services.AddEstructuraApplicationServices();

// Infrastructure + Application · Seguridad (roles, permisos, asignaciones).
builder.Services.AddSeguridadRepositories();
builder.Services.AddSeguridadApplicationServices();

builder.Services.AddRecursosRepositories();
builder.Services.AddRecursosApplicationServices();

builder.Services.AddDisponibilidadRepositories();
builder.Services.AddDisponibilidadApplicationServices();

builder.Services.AddReservasRepositories();
builder.Services.AddReservasApplicationServices();

builder.Services.AddAuditoriaRepositories();
builder.Services.AddAuditoriaApplicationServices();

builder.Services.AddConfiguracionRepositories();
builder.Services.AddConfiguracionApplicationServices();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Falta configuración Jwt en appsettings.");

if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key debe tener al menos 32 caracteres.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppConstants.Policies.AdminOnly,
        p => p.RequireRole(AppConstants.Roles.SuperAdmin, AppConstants.Roles.Admin));
    options.AddPolicy(AppConstants.Policies.SuperAdminOnly,
        p => p.RequireRole(AppConstants.Roles.SuperAdmin));
    options.AddPolicy(AppConstants.Policies.SolicitanteOnly,
        p => p.RequireRole(AppConstants.Roles.Solicitante));
});

builder.Services.AddControllers();

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();

    // Fallback dev: sirve _framework desde el bin del Client si MapStaticAssets falla (404/SRI tras rebuild).
    var clientFrameworkPath = Path.GetFullPath(Path.Combine(
        app.Environment.ContentRootPath,
        "..", "edificio_digital.Client",
        "bin", "Debug", "net10.0", "wwwroot", "_framework"));

    if (Directory.Exists(clientFrameworkPath))
    {
        app.UseStaticFiles(new StaticFileOptions
        {
            RequestPath = "/_framework",
            FileProvider = new PhysicalFileProvider(clientFrameworkPath),
            OnPrepareResponse = ctx =>
            {
                ctx.Context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
                ctx.Context.Response.Headers["Pragma"] = "no-cache";
            }
        });
    }
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

// MapStaticAssets sirve wwwroot + _framework (WASM). No usar UseStaticFiles aquí:
// puede interferir con los assets con huella del cliente y provocar 404/SRI en `/_framework/*`.

app.Use(async (context, next) =>
{
    // connect-src: en Development las DevTools pueden pedir fuentes TS del runtime WASM (raw.githubusercontent.com).
    var connectSrc = app.Environment.IsDevelopment()
        ? "connect-src 'self' https://raw.githubusercontent.com https://cdn.jsdelivr.net; "
        : "connect-src 'self' https://cdn.jsdelivr.net; ";

    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), interest-cohort=()";
    headers["Cross-Origin-Opener-Policy"] = "same-origin";
    headers["Cross-Origin-Resource-Policy"] = "same-origin";
    headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self' 'wasm-unsafe-eval' https://cdn.jsdelivr.net; " +
        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net; " +
        "font-src 'self' https://fonts.gstatic.com; " +
        "img-src 'self' data: blob:; " +
        connectSrc +
        "frame-ancestors 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self'; " +
        "object-src 'none';";
    await next();
});

app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

// ShortCircuit: responde assets estáticos sin pasar por endpoints posteriores (menos 404/SRI en dev).
app.MapStaticAssets().ShortCircuit();
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(edificio_digital.Client._Imports).Assembly);

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
        await DbSeeder.SeedAsync(db, hasher, resetSeedCredentials: env.IsDevelopment());
    }
    catch (Exception ex)
    {
        logger.LogError(ex,
            "No se pudo conectar a PostgreSQL o ejecutar el seeder. " +
            "Revisa ConnectionStrings:PostgreSql en appsettings.json y que el servicio esté activo.");
    }
}

app.Run();
