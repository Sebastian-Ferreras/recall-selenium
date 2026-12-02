using Recall.E2E.Framework.Config;

namespace Recall.E2E.Framework.Model;

public record RunSummary(
    DateTime StartedAt,
    DateTime FinishedAt,
    BrowserKind Browser,
    string BaseUrl,
    bool Headless,
    IReadOnlyList<TestResult> Results)
{
    public int Total => Results.Count;
    public int PassedCount => Results.Count(r => r.Passed);
    public int FailedCount => Total - PassedCount;
    public TimeSpan Duration => FinishedAt - StartedAt;
    public double PassRate => Total == 0 ? 0 : PassedCount * 100.0 / Total;
}
