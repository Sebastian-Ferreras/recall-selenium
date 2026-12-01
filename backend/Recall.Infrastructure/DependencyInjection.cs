using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Recall.Application.Interfaces;
using Recall.Infrastructure.Persistence;
using Recall.Infrastructure.Repositories;
using Recall.Infrastructure.Security;

namespace Recall.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=recall.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IDeckRepository, DeckRepository>();
        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton(CreateJwtOptions(configuration));
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }

    // La clave no se versiona porque el repo es publico, si falta se genera una al arrancar
    private static JwtOptions CreateJwtOptions(IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtOptions.SectionName);
        var options = new JwtOptions
        {
            Issuer = section["Issuer"] ?? string.Empty,
            Audience = section["Audience"] ?? string.Empty,
            Key = section["Key"] ?? string.Empty
        };

        if (int.TryParse(section["ExpirationHours"], out var hours) && hours > 0)
        {
            options.ExpirationHours = hours;
        }

        if (string.IsNullOrWhiteSpace(options.Key))
        {
            options.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            Console.WriteLine("warn: Jwt:Key no esta configurada, se genero una clave aleatoria: las sesiones caducan al reiniciar la API");
        }
        else if (options.Key.Length < JwtOptions.MinKeyLength)
        {
            throw new InvalidOperationException($"Jwt:Key debe tener al menos {JwtOptions.MinKeyLength} caracteres");
        }

        return options;
    }

    public static async Task ApplyMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
