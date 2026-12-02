using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class SmokeCases
{
    private const string Story = "SMOKE";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("SMOKE-1", Story, TestType.HappyPath,
            "Abre el login sin sesion", OpensLoginWithoutSessionAsync);
        yield return new TestCase("SMOKE-2", Story, TestType.HappyPath,
            "Muestra el mazo creado por la api con sesion inyectada", ShowsDeckCreatedByApiAsync);
    }

    private static Task OpensLoginWithoutSessionAsync(TestContext context)
    {
        context.Driver.Navigate().GoToUrl(context.Settings.BaseUrl + "/");

        var login = new LoginPage(context.Driver, context.Settings);
        login.WaitForPath("/login.html");

        Check.True(login.IsDisplayed, "El formulario de login deberia verse");
        return Task.CompletedTask;
    }

    private static async Task ShowsDeckCreatedByApiAsync(TestContext context)
    {
        var user = await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();
        context.SignIn("/");

        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();

        Check.True(decks.HasDeck(deck.Name), $"La lista deberia mostrar el mazo '{deck.Name}'");
        Check.Equal("0 tarjetas", decks.CardCountText(deck.Name), "Tarjetas del mazo");
        Check.Equal(user.UserName, decks.Header.CurrentUser, "Usuario de la cabecera");
    }
}
