using BCrypt.Net;
using Recall.Application.Interfaces;

namespace Recall.Infrastructure.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    // La variante Enhanced aplica SHA-384 antes de bcrypt: bcrypt ignora todo lo que pasa de 72 bytes y las contrasenas llegan a 100 caracteres
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);

    public bool Verify(string password, string storedHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(password, storedHash);
        }
        catch (SaltParseException)
        {
            return false;
        }
    }
}
