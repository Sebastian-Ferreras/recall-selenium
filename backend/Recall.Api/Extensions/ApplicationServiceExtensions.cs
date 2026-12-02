using Recall.Application.Interfaces;
using Recall.Application.Services;

namespace Recall.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDeckService, DeckService>();
        services.AddScoped<ICardService, CardService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
