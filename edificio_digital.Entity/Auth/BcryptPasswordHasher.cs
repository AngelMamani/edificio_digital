using edificio_digital.Models.Domain.Auth;

namespace edificio_digital.Entity.Auth;

// Implementación BCrypt del puerto IPasswordHasher (detalle técnico de Infrastructure).
public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    // Genera hash de contraseña en texto plano.
    public string Hash(string plain) =>
        BCrypt.Net.BCrypt.HashPassword(plain, WorkFactor);

    // Compara contraseña con hash almacenado; false si hash inválido.
    public bool Verify(string plain, string hash)
    {
        if (string.IsNullOrEmpty(hash)) return false;
        try
        {
            return BCrypt.Net.BCrypt.Verify(plain, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}
