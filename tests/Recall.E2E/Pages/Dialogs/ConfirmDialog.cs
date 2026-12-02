using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages.Dialogs;

public class ConfirmDialog(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public ConfirmDialog WaitOpen()
    {
        WaitVisible("delete-dialog");
        return this;
    }

    public void WaitClosed() => WaitHidden("delete-dialog");

    public bool IsOpen => IsVisible("delete-dialog");

    public string Text => TextOf("delete-text");

    public void Confirm()
    {
        ClickCss("#delete-dialog [data-confirm]");
        WaitClosed();
    }

    public void Cancel()
    {
        ClickCss("#delete-dialog [data-close]");
        WaitClosed();
    }
}
