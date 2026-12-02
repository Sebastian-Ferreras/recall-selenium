namespace Recall.E2E.Framework.Config;

public enum BrowserKind
{
    Chrome,
    Brave
}

public class TestSettings
{
    public string BaseUrl { get; init; } = "http://localhost:5080";
    public BrowserKind Browser { get; init; } = BrowserKind.Chrome;
    public string? BrowserPath { get; init; }
    public bool Headless { get; init; }
    public TimeSpan DefaultWait { get; init; } = TimeSpan.FromSeconds(10);
    public string RunFolder { get; init; } = CreateRunFolder();

    public string ScreenshotsFolder => Path.Combine(RunFolder, "screenshots");

    private static string CreateRunFolder() =>
        Path.Combine(FindProjectFolder(), "Reports", DateTime.Now.ToString("yyyyMMdd-HHmmss"));

    // Se sube desde bin para que Reports quede junto al csproj
    private static string FindProjectFolder()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Recall.E2E.csproj")))
            {
                return folder.FullName;
            }
            folder = folder.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
