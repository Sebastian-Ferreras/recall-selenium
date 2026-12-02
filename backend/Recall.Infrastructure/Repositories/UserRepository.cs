using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Recall.Application.Interfaces;
using Recall.Domain.Entities;
using Recall.Infrastructure.Persistence;

namespace Recall.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    private const int SqliteConstraintError = 19;

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default)
    {
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName, ct);
    }

    public async Task<bool> ExistsAsync(string userName, CancellationToken ct = default)
    {
        return await db.Users.AnyAsync(u => u.UserName == userName, ct);
    }

    // Devuelve null si dos registros simultaneos chocan con el indice unico
    public async Task<User?> AddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(ct);
            return user;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError })
        {
            db.Entry(user).State = EntityState.Detached;
            return null;
        }
    }
}
