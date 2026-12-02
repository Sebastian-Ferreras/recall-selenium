using OpenQA.Selenium;
using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu1RegisterCases
{
    private const string Story = "HU-1";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-1.1", Story, TestType.HappyPath,
            "Registra un usuario nuevo e inicia sesion", RegistersNewUserAsync);
        yield return new TestCase("TC-1.2", Story, TestType.Negative,
            "Rechaza un usuario que ya existe", RejectsExistingUserAsync);
        yield return new TestCase("TC-1.3", Story, TestType.Boundary,
            "Rechaza una contrasena de 7 y acepta una de 8", PasswordLengthBoundaryAsync);
    }

    private static Task RegistersNewUserAsync(TestContext context)
    {
        var userName = TestData.UniqueUserName();
        var register = new RegisterPage(context.Driver, context.Settings).Open();

        register.Register(userName, TestData.Password, TestData.Password);
        register.WaitForPath("/");

        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        Check.True(decks.IsEmptyStateVisible, "Un usuario nuevo deberia ver el estado vacio");
        Check.Equal(userName, decks.Header.CurrentUser, "Usuario de la cabecera");
        return Task.CompletedTask;
    }

    private static async Task RejectsExistingUserAsync(TestContext context)
    {
        var existing = await context.CreateUserAsync();
        var register = new RegisterPage(context.Driver, context.Settings).Open();

        register.Register(existing.UserName, TestData.Password, TestData.Password);

        Check.Equal("El usuario no esta disponible", register.WaitUserNameError(), "Error del usuario");
        Check.Equal("/register.html", register.CurrentPath, "Pagina actual");
        Check.True(IsSessionEmpty(context), "No deberia haber sesion iniciada");
    }

    private static Task PasswordLengthBoundaryAsync(TestContext context)
    {
        var userName = TestData.UniqueUserName();
        var register = new RegisterPage(context.Driver, context.Settings).Open();

        var tooShort = TestData.Text(7);
        register.Register(userName, tooShort, tooShort);

        Check.NotEmpty(register.WaitPasswordError(), "Error de la contrasena de 7");
        Check.Equal("/register.html", register.CurrentPath, "Pagina tras la contrasena de 7");

        // Si el intento de 7 hubiera creado la cuenta, este daria 409 y no entraria
        var minimum = TestData.Text(8);
        register.Register(userName, minimum, minimum);
        register.WaitForPath("/");

        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        Check.Equal(userName, decks.Header.CurrentUser, "Usuario de la cabecera");
        return Task.CompletedTask;
    }

    private static bool IsSessionEmpty(TestContext context) =>
        ((IJavaScriptExecutor)context.Driver).ExecuteScript("return sessionStorage.getItem('recall-token');") is null;
}
