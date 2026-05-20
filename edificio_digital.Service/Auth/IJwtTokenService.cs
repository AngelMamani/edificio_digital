using edificio_digital.Models.Domain.Auth;

namespace edificio_digital.Service.Auth;

// Generación JWT y manejo de refresh tokens (valor aleatorio + hash para BD).
public interface IJwtTokenService
{
    // JWT firmado con id, email, nombre y roles.
    AccessTokenResult CreateAccessToken(UserCredential user);

    // Refresh en texto plano (solo se entrega al cliente una vez).
    string CreateRefreshTokenValue();

    // SHA-256 del refresh para persistir sin guardar el valor en claro.
    string HashRefreshToken(string token);
}

// Token JWT y fecha de expiración UTC.
public record AccessTokenResult(string Token, DateTime ExpiresAt);
