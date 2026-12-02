namespace Recall.E2E.Framework.Config;

public class RunOptions
{
    public const string Usage = """
        Uso: dotnet run --project tests/Recall.E2E -- [opciones]
          --story <HU-n>          Ejecuta solo una historia
          --case <TC-x.y>         Ejecuta solo un caso
          --browser <chrome|brave> Navegador (por defecto chrome)
          --browser-path <ruta>   Ruta del ejecutable del navegador
          --headless              Ejecuta sin ventana
          --base-url <url>        URL de la app (por defecto http://localhost:5080)
        """;

    public string? Story { get; private set; }
    public string? Case { get; private set; }
    public BrowserKind Browser { get; private set; } = BrowserKind.Chrome;
    public string? BrowserPath { get; private set; }
    public bool Headless { get; private set; }
    public string? BaseUrl { get; private set; }

    public static bool TryParse(string[] args, out RunOptions options, out string? error)
    {
        options = new RunOptions();
        error = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--headless")
            {
                options.Headless = true;
                continue;
            }

            if (arg is not ("--story" or "--case" or "--browser" or "--browser-path" or "--base-url"))
            {
                error = $"Argumento desconocido: {arg}";
                return false;
            }

            if (i + 1 >= args.Length || args[i + 1].StartsWith("--"))
            {
                error = $"Falta el valor de {arg}";
                return false;
            }

            var value = args[++i];
            switch (arg)
            {
                case "--story":
                    options.Story = value;
                    break;
                case "--case":
                    options.Case = value;
                    break;
                case "--browser-path":
                    options.BrowserPath = value;
                    break;
                case "--base-url":
                    options.BaseUrl = value.TrimEnd('/');
                    break;
                case "--browser":
                    if (!Enum.TryParse<BrowserKind>(value, true, out var browser) || !Enum.IsDefined(browser))
                    {
                        error = $"Navegador no soportado: {value}";
                        return false;
                    }
                    options.Browser = browser;
                    break;
            }
        }

        return true;
    }
}
