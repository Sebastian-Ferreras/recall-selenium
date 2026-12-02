using Recall.Domain.Entities;

namespace Recall.Application.Interfaces;

public record TokenResult(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    TokenResult Create(User user);
}
