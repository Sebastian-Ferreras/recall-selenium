using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages;

public class LoginPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public LoginPage Open()
    {
        Open("/login.html");
        WaitVisible("auth-submit");
        return this;
    }

    public bool IsDisplayed => CurrentPath == "/login.html" && IsVisible("auth-submit");

    public void Login(string userName, string password)
    {
        Type("username", userName);
        Type("password", password);
        Click("auth-submit");
    }

    public string UserNameError => ErrorOf("username-error");
    public string PasswordError => ErrorOf("password-error");
    public string FormError => ErrorOf("form-error");

    public string WaitUserNameError() => WaitErrorOf("username-error");
    public string WaitPasswordError() => WaitErrorOf("password-error");
    public string WaitFormError() => WaitErrorOf("form-error");

    public RegisterPage GoToRegister()
    {
        Click("to-register");
        WaitForPath("/register.html");
        return new RegisterPage(Driver, Settings);
    }
}
