using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu2LoginCases
{
    private const string Story = "HU-2";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-2.1", Story, TestType.HappyPath,
            "Inicia sesion con credenciales validas", LogsInAsync);
        yield return new TestCase("TC-2.2", Story, TestType.Negative,
            "Rechaza una contrasena incorrecta", RejectsWrongPasswordAsync);
        yield return new TestCase("TC-2.3", Story, TestType.Boundary,
            "Rechaza un usuario de 51 caracteres y valida uno de 50", UserNameLengthBoundaryAsync);
    }

    private static async Task LogsInAsync(TestContext context)
    {
        var user = await context.CreateUserAsync();
        var login = new LoginPage(context.Driver, context.Settings).Open();

        login.Login(user.UserName, TestData.Password);
        login.WaitForPath("/");

        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        Check.Equal(user.UserName, decks.Header.CurrentUser, "Usuario de la cabecera");

        context.Driver.Navigate().Refresh();

        var afterRefresh = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        Check.Equal("/", afterRefresh.CurrentPath, "Pagina tras recargar");
        Check.Equal(user.UserName, afterRefresh.Header.CurrentUser, "Usuario tras recargar");
    }

    private static async Task RejectsWrongPasswordAsync(TestContext context)
    {
        var user = await context.CreateUserAsync();
        var login = new LoginPage(context.Driver, context.Settings).Open();

        login.Login(user.UserName, TestData.Password + "x");
        var wrongPasswordMessage = login.WaitFormError();

        Check.NotEmpty(wrongPasswordMessage, "Mensaje con contrasena incorrecta");
        Check.Equal("/login.html", login.CurrentPath, "Pagina actual");

        // El mismo mensaje evita revelar si el usuario existe
        login.Login(TestData.UniqueUserName(), TestData.Password);
        var unknownUserMessage = login.WaitFormError();

        Check.Equal(wrongPasswordMessage, unknownUserMessage, "Mensaje con usuario inexistente");
        Check.Equal("/login.html", login.CurrentPath, "Pagina con usuario inexistente");
    }

    private static Task UserNameLengthBoundaryAsync(TestContext context)
    {
        var login = new LoginPage(context.Driver, context.Settings).Open();

        login.Login(TestData.Text(51), TestData.Password);

        Check.NotEmpty(login.WaitUserNameError(), "Error del usuario de 51");
        Check.Equal("/login.html", login.CurrentPath, "Pagina con 51 caracteres");

        // Con 50 la validacion pasa y solo fallan las credenciales
        login.Login(TestData.Text(50), TestData.Password);

        Check.NotEmpty(login.WaitFormError(), "Error de credenciales con 50");
        Check.Equal("", login.UserNameError, "Error del usuario con 50");
        Check.Equal("/login.html", login.CurrentPath, "Pagina con 50 caracteres");
        return Task.CompletedTask;
    }
}
