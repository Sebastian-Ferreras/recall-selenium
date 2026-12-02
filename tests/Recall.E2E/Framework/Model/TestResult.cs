namespace Recall.E2E.Framework.Model;

public record TestResult(TestCase Case, bool Passed, TimeSpan Duration, string? Error, string? ScreenshotPath);
