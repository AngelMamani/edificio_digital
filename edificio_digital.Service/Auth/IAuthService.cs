using edificio_digital.Models.Auth;

namespace edificio_digital.Service.Auth;

// Contrato de autenticación: login, refresh y logout.
public interface IAuthService
{
    // Valida credenciales; emite JWT y refresh token (hash en BD).
    Task<AuthLoginResultDto> LoginAsync(LoginRequestDto request);

    // Renueva access token con refresh válido; rota el refresh anterior.
    Task<RefreshTokenResultDto> RefreshAsync(string refreshToken);

    // Revoca refresh token en servidor (logout).
    Task LogoutAsync(string refreshToken);
}
