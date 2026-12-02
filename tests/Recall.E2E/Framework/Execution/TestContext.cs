using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Framework.Execution;

public class TestContext(IWebDriver driver, TestSettings settings) : IAsyncDisposable
{
    public IWebDriver Driver { get; } = driver;
    public TestSettings Settings { get; } = settings;

    public ValueTask DisposeAsync()
    {
        Driver.Quit();
        return ValueTask.CompletedTask;
    }
}
