using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using edificio_digital.Models.Common;
using edificio_digital.Models.Domain.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace edificio_digital.Service.Auth;

// Implementación JWT: claims, firma HMAC y refresh (valor + hash). Config en JwtSettings.
public class JwtTokenService(IOptions<JwtSettings> options) : IJwtTokenService
{
    private readonly JwtSettings _settings = options.Value;

    // Arma claims y devuelve JWT con expiración según AccessTokenMinutes.
    public AccessTokenResult CreateAccessToken(UserCredential user)
    {
        var claims = new List<Claim>
        {
            new(AppConstants.Claims.UserId, user.Id.ToString()),
            new(AppConstants.Claims.Email, user.Email),
            new(AppConstants.Claims.NombreCompleto, user.NombreCompleto),
            new(ClaimTypes.Name, user.NombreCompleto),
            new(ClaimTypes.Email, user.Email),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in user.Roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        if (user.DependenciaId is Guid dependenciaId && dependenciaId != Guid.Empty)
            claims.Add(new Claim(AppConstants.Claims.DependenciaId, dependenciaId.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new AccessTokenResult(tokenString, expires);
    }

    // 64 bytes aleatorios en Base64.
    public string CreateRefreshTokenValue()
    {
        var bytes = new byte[64];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    // Hash hexadecimal SHA-256 del refresh.
    public string HashRefreshToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}
