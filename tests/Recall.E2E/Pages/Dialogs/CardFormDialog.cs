using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages.Dialogs;

public class CardFormDialog(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public CardFormDialog WaitOpen()
    {
        WaitVisible("card-dialog");
        WaitVisible("card-question");
        return this;
    }

    public void WaitClosed() => WaitHidden("card-dialog");

    public bool IsOpen => IsVisible("card-dialog");

    public CardFormDialog Fill(string question, string answer)
    {
        Type("card-question", question);
        Type("card-answer", answer);
        return this;
    }

    public void Submit() => Click("card-submit");

    public void Save(string question, string answer)
    {
        Fill(question, answer);
        Submit();
        WaitClosed();
    }

    public void Cancel()
    {
        ClickCss("#card-dialog [data-close]");
        WaitClosed();
    }

    public string QuestionValue => Find("card-question").GetAttribute("value") ?? "";
    public string AnswerValue => Find("card-answer").GetAttribute("value") ?? "";
    public string QuestionError => ErrorOf("card-question-error");
    public string AnswerError => ErrorOf("card-answer-error");
    public string FormError => ErrorOf("card-form-error");

    public string WaitQuestionError() => WaitErrorOf("card-question-error");
    public string WaitAnswerError() => WaitErrorOf("card-answer-error");
    public string WaitFormError() => WaitErrorOf("card-form-error");
}
