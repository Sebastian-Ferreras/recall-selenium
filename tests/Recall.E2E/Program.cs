using Recall.E2E.Cases;
using Recall.E2E.Framework.Config;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Framework.Reporting;

if (!RunOptions.TryParse(args, out var options, out var error))
{
    Console.WriteLine(error);
    Console.WriteLine(RunOptions.Usage);
    return 1;
}

var settings = new TestSettings
{
    BaseUrl = options.BaseUrl ?? new TestSettings().BaseUrl,
    Browser = options.Browser,
    BrowserPath = options.BrowserPath,
    Headless = options.Headless
};

if (!await IsAppRunningAsync(settings.BaseUrl))
{
    Console.WriteLine($"La app no responde en {settings.BaseUrl}");
    Console.WriteLine("Levantala con: dotnet run --project backend/Recall.Api");
    return 1;
}

var cases = new List<TestCase>();
cases.AddRange(Hu1RegisterCases.All());
cases.AddRange(Hu2LoginCases.All());
cases.AddRange(Hu3CreateDeckCases.All());
cases.AddRange(Hu4EditDeckCases.All());
cases.AddRange(Hu5DeleteDeckCases.All());
cases.AddRange(Hu6CreateCardCases.All());
cases.AddRange(Hu7EditDeleteCardCases.All());

var selected = cases
    .Where(c => options.Story is null || c.Story.Equals(options.Story, StringComparison.OrdinalIgnoreCase))
    .Where(c => options.Case is null || c.Id.Equals(options.Case, StringComparison.OrdinalIgnoreCase))
    .ToList();

if (selected.Count == 0)
{
    Console.WriteLine("0 casos para ejecutar");
    return 0;
}

var startedAt = DateTime.Now;
var results = await new TestRunner(settings).RunAsync(selected);
var summary = new RunSummary(startedAt, DateTime.Now, settings.Browser, settings.BaseUrl, settings.Headless, results);

Console.WriteLine();
Console.WriteLine($"Total: {summary.Total}  Pasan: {summary.PassedCount}  Fallan: {summary.FailedCount}");
Console.WriteLine($"Capturas: {settings.ScreenshotsFolder}");

try
{
    var reportPath = ReportWriter.Write(summary, settings.RunFolder);
    Console.WriteLine($"Reporte: {reportPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"No se pudo escribir el reporte: {ex.Message}");
}

return summary.FailedCount == 0 ? 0 : 1;

static async Task<bool> IsAppRunningAsync(string baseUrl)
{
    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
    try
    {
        using var response = await client.GetAsync(baseUrl);
        return response.IsSuccessStatusCode;
    }
    catch (HttpRequestException)
    {
        return false;
    }
    catch (TaskCanceledException)
    {
        return false;
    }
}
