using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu5DeleteDeckCases
{
    private const string Story = "HU-5";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-5.1", Story, TestType.HappyPath,
            "Elimina un mazo al confirmar", DeletesDeckAsync);
        yield return new TestCase("TC-5.2", Story, TestType.Negative,
            "Conserva el mazo al cancelar la confirmacion", KeepsDeckOnCancelAsync);
        yield return new TestCase("TC-5.3", Story, TestType.Boundary,
            "Muestra el estado vacio al eliminar el unico mazo", DeletesLastDeckAsync);
    }

    private static async Task DeletesDeckAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var target = await context.CreateDeckAsync();
        var other = await context.CreateDeckAsync();
        var decks = OpenDecks(context, target.Name, other.Name);

        decks.Delete(target.Name).Confirm();
        decks.WaitDeckGone(target.Name);

        Check.True(decks.HasDeck(other.Name), "El otro mazo sigue en la lista");

        var saved = await context.GetDecksAsync();
        Check.Equal(1, saved.Count, "Mazos en la API");
        Check.Equal(other.Name, saved[0].Name, "Mazo que queda en la API");
    }

    private static async Task KeepsDeckOnCancelAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();
        var decks = OpenDecks(context, deck.Name);

        decks.Delete(deck.Name).Cancel();

        Check.True(decks.HasDeck(deck.Name), "El mazo sigue en la lista");

        var saved = await context.GetDecksAsync();
        Check.Equal(1, saved.Count, "Mazos en la API");
        Check.Equal(deck.Name, saved[0].Name, "Mazo en la API");
    }

    private static async Task DeletesLastDeckAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();

        // La tarjeta prueba que el borrado en cascada no deja el mazo a medias
        await context.CreateCardAsync(deck.Id, "Hola", "Hello");
        var decks = OpenDecks(context, deck.Name);

        decks.Delete(deck.Name).Confirm();
        decks.WaitEmptyState();

        Check.False(decks.HasDeck(deck.Name), "El mazo ya no esta en la lista");
        Check.Equal(0, (await context.GetDecksAsync()).Count, "Mazos en la API");
    }

    // Los mazos se crean por la API para que el caso pruebe solo el borrado
    private static DecksPage OpenDecks(TestContext context, params string[] expectedDecks)
    {
        context.SignIn("/");
        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        foreach (var name in expectedDecks)
        {
            decks.WaitDeckPresent(name);
        }
        return decks;
    }
}
