using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages;

public abstract class BasePage(IWebDriver driver, TestSettings settings)
{
    protected IWebDriver Driver { get; } = driver;
    protected TestSettings Settings { get; } = settings;
    protected WebDriverWait Wait { get; } = new(driver, settings.DefaultWait);

    public string CurrentPath => new Uri(Driver.Url).AbsolutePath;

    protected void Open(string path) => Driver.Navigate().GoToUrl(Settings.BaseUrl + path);

    public void WaitForPath(string path) => Wait.Until(d => new Uri(d.Url).AbsolutePath == path);

    protected IWebElement Find(string id) => Driver.FindElement(By.Id(id));

    protected IWebElement WaitVisible(string id) =>
        Wait.Until(d =>
        {
            var element = FindOrNull(d, id);
            return element is { Displayed: true } ? element : null;
        })!;

    protected void WaitHidden(string id) =>
        Wait.Until(d => FindOrNull(d, id) is not { Displayed: true });

    protected bool IsVisible(string id) => FindOrNull(Driver, id) is { Displayed: true };

    protected void Type(string id, string text)
    {
        var field = WaitVisible(id);
        field.Clear();
        field.SendKeys(text);
    }

    protected void Click(string id)
    {
        Wait.Until(d =>
        {
            var element = FindOrNull(d, id);
            return element is { Displayed: true, Enabled: true } ? element : null;
        })!.Click();
    }

    protected void ClickCss(string selector)
    {
        Wait.Until(d =>
        {
            var element = d.FindElements(By.CssSelector(selector)).FirstOrDefault();
            return element is { Displayed: true, Enabled: true } ? element : null;
        })!.Click();
    }

    protected string TextOf(string id) => WaitVisible(id).Text;

    // Un error oculto devuelve cadena vacia y no espera
    protected string ErrorOf(string id) => IsVisible(id) ? Find(id).Text : "";

    protected string WaitErrorOf(string id) => TextOf(id);

    private static IWebElement? FindOrNull(IWebDriver driver, string id)
    {
        try
        {
            return driver.FindElement(By.Id(id));
        }
        catch (NoSuchElementException)
        {
            return null;
        }
    }
}
