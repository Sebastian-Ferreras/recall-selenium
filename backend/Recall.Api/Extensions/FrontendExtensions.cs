using Microsoft.Extensions.FileProviders;

namespace Recall.Api.Extensions;

public static class FrontendExtensions
{
    public static IServiceCollection AddFrontendFiles(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // la ruta es relativa a backend/Recall.Api porque el frontend vive fuera del proyecto
        var path = configuration["Frontend:Path"];
        var fullPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, path ?? ""));
        if (string.IsNullOrEmpty(path) || !Directory.Exists(fullPath))
        {
            throw new InvalidOperationException($"No se encontro la carpeta del frontend en {fullPath}");
        }

        services.AddSingleton(new FrontendFiles(new PhysicalFileProvider(fullPath)));

        return services;
    }

    public static WebApplication UseFrontendFiles(this WebApplication app)
    {
        var provider = app.Services.GetRequiredService<FrontendFiles>().Provider;

        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = provider });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = provider });

        return app;
    }

    private sealed record FrontendFiles(IFileProvider Provider);
}
