using Recall.Domain.Entities;

namespace Recall.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default);
    Task<bool> ExistsAsync(string userName, CancellationToken ct = default);
    Task<User?> AddAsync(User user, CancellationToken ct = default);
}
