using OpenQA.Selenium;
using Recall.E2E.Framework.Config;

namespace Recall.E2E.Pages;

public class HeaderBar(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public string CurrentUser => TextOf("current-user");

    public LoginPage Logout()
    {
        if (!IsVisible("user-panel"))
        {
            Click("user-menu");
        }
        Click("logout");
        WaitForPath("/login.html");
        return new LoginPage(Driver, Settings);
    }
}
