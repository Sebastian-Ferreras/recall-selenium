namespace Recall.E2E.Framework;

public record TestResult(TestCase Case, bool Passed, TimeSpan Duration, string? Error, string? ScreenshotPath);
