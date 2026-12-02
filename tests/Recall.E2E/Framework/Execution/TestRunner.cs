using System.Diagnostics;
using System.Globalization;
using OpenQA.Selenium;
using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Config;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Model;

namespace Recall.E2E.Framework.Execution;

public class TestRunner(TestSettings settings)
{
    public async Task<IReadOnlyList<TestResult>> RunAsync(IEnumerable<TestCase> cases)
    {
        using var http = new HttpClient { BaseAddress = new Uri(settings.BaseUrl) };
        var api = new ApiClient(http);
        var results = new List<TestResult>();
        foreach (var testCase in cases)
        {
            var result = await RunCaseAsync(testCase, api);
            results.Add(result);
            Print(result);
        }
        return results;
    }

    private async Task<TestResult> RunCaseAsync(TestCase testCase, ApiClient api)
    {
        TestContext? context = null;
        string? error = null;
        string? screenshot = null;
        var watch = Stopwatch.StartNew();

        try
        {
            context = new TestContext(DriverFactory.Create(settings), settings, api);
            await testCase.Run(context);
        }
        catch (CheckFailedException ex)
        {
            error = ex.Message;
        }
        catch (Exception ex)
        {
            error = $"{ex.GetType().Name}: {ex.Message}";
        }
        finally
        {
            watch.Stop();
            if (context is not null)
            {
                try
                {
                    screenshot = TakeScreenshot(context.Driver, testCase.Id);
                }
                catch (Exception ex)
                {
                    // La captura no debe tapar el error del caso
                    error = AppendNote(error, $"No se pudo guardar la captura: {ex.Message}");
                }

                try
                {
                    await context.CleanupAsync();
                }
                catch (Exception ex)
                {
                    error = AppendNote(error, $"No se pudo limpiar los datos: {ex.Message}");
                }

                await context.DisposeAsync();
            }
        }

        return new TestResult(testCase, error is null, watch.Elapsed, error, screenshot);
    }

    private static string AppendNote(string? error, string note) =>
        error is null ? note : $"{error} | {note}";

    private string TakeScreenshot(IWebDriver driver, string caseId)
    {
        Directory.CreateDirectory(settings.ScreenshotsFolder);
        var fileName = $"{caseId}.png";
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(Path.Combine(settings.ScreenshotsFolder, fileName));
        return $"screenshots/{fileName}";
    }

    private static void Print(TestResult result)
    {
        var seconds = result.Duration.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture);
        var label = result.Passed ? "[PASA]" : "[FALLA]";
        Console.WriteLine($"{label} {result.Case.Id} {result.Case.Name} ({seconds} s)");
        if (result.Error is not null)
        {
            Console.WriteLine($"        {result.Error}");
        }
    }
}
