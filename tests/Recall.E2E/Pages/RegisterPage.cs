using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages;

public class RegisterPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public RegisterPage Open()
    {
        Open("/register.html");
        WaitVisible("auth-submit");
        return this;
    }

    public void Register(string userName, string password, string confirm)
    {
        Type("username", userName);
        Type("password", password);
        Type("password-confirm", confirm);
        Click("auth-submit");
    }

    public string UserNameError => ErrorOf("username-error");
    public string PasswordError => ErrorOf("password-error");
    public string ConfirmError => ErrorOf("password-confirm-error");
    public string FormError => ErrorOf("form-error");

    public string WaitUserNameError() => WaitErrorOf("username-error");
    public string WaitPasswordError() => WaitErrorOf("password-error");
    public string WaitConfirmError() => WaitErrorOf("password-confirm-error");
    public string WaitFormError() => WaitErrorOf("form-error");

    public LoginPage GoToLogin()
    {
        Click("to-login");
        WaitForPath("/login.html");
        return new LoginPage(Driver, Settings);
    }
}
