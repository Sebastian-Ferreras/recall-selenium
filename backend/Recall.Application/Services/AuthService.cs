using Recall.Application.DTOs;
using Recall.Application.Interfaces;
using Recall.Domain.Entities;

namespace Recall.Application.Services;

public class AuthService(IUserRepository users, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
    private static string? _dummyHash;

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var userName = request.UserName.Trim();

        if (await users.ExistsAsync(userName, ct))
        {
            return null;
        }

        var user = await users.AddAsync(new User
        {
            UserName = userName,
            PasswordHash = hasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        }, ct);

        return user is null ? null : ToResponse(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByUserNameAsync(request.UserName.Trim(), ct);

        if (user is null)
        {
            // Verifica igual para que el tiempo no revele si el usuario existe
            hasher.Verify(request.Password, _dummyHash ??= hasher.Hash("contrasena-ficticia"));
            return null;
        }

        return hasher.Verify(request.Password, user.PasswordHash) ? ToResponse(user) : null;
    }

    private AuthResponse ToResponse(User user)
    {
        var token = tokens.Create(user);
        return new AuthResponse(token.Token, user.UserName, token.ExpiresAt);
    }
}
