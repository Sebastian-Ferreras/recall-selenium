using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Recall.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <exception cref="InvalidOperationException">El token no trae un sub numerico</exception>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        // Se lee sub tal cual porque MapInboundClaims esta desactivado
        var value = user.FindFirstValue(JwtRegisteredClaimNames.Sub);

        // Solo falla si el endpoint no exige Authorize
        return int.TryParse(value, out var userId)
            ? userId
            : throw new InvalidOperationException("El usuario autenticado no tiene un identificador valido");
    }
}
