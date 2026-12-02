using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages.Dialogs;

public class DeckFormDialog(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public DeckFormDialog WaitOpen()
    {
        WaitVisible("deck-dialog");
        WaitVisible("deck-name");
        return this;
    }

    public void WaitClosed() => WaitHidden("deck-dialog");

    public bool IsOpen => IsVisible("deck-dialog");

    public DeckFormDialog Fill(string name, string? description = null)
    {
        Type("deck-name", name);
        if (description is not null)
        {
            Type("deck-desc", description);
        }
        return this;
    }

    public void Submit() => Click("deck-submit");

    public void Save(string name, string? description = null)
    {
        Fill(name, description);
        Submit();
        WaitClosed();
    }

    public void Cancel()
    {
        ClickCss("#deck-dialog [data-close]");
        WaitClosed();
    }

    public string Title => TextOf("deck-dialog-title");
    public string NameValue => Find("deck-name").GetAttribute("value") ?? "";
    public string NameError => ErrorOf("deck-name-error");
    public string DescriptionError => ErrorOf("deck-desc-error");
    public string FormError => ErrorOf("deck-form-error");

    public string WaitNameError() => WaitErrorOf("deck-name-error");
    public string WaitDescriptionError() => WaitErrorOf("deck-desc-error");
    public string WaitFormError() => WaitErrorOf("deck-form-error");
}
