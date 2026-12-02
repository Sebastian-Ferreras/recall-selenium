using BCrypt.Net;
using Recall.Application.Interfaces;

namespace Recall.Infrastructure.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    // Enhanced aplica SHA-384 antes porque bcrypt ignora lo que pasa de 72 bytes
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
