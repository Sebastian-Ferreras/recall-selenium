using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Recall.E2E.Framework.Config;

public static class DriverFactory
{
    public static IWebDriver Create(TestSettings settings)
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1366,900");
        // Evita la espera de 150 ms de la transicion entre paginas
        options.AddArgument("--force-prefers-reduced-motion");
        options.AddArgument("--no-first-run");
        options.AddArgument("--disable-notifications");
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        var binary = settings.BrowserPath
            ?? (settings.Browser == BrowserKind.Brave ? FindBrave() : null);
        if (binary is not null)
        {
            options.BinaryLocation = binary;
        }

        var driver = new ChromeDriver(options);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        return driver;
    }

    private static string FindBrave()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "BraveSoftware", "Brave-Browser", "Application", "brave.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BraveSoftware", "Brave-Browser", "Application", "brave.exe")
        };

        return candidates.FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException("No se encontro brave.exe. Usa --browser-path con la ruta del ejecutable");
    }
}
