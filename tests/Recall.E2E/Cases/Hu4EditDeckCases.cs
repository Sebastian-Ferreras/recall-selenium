using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu4EditDeckCases
{
    private const string Story = "HU-4";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-4.1", Story, TestType.HappyPath,
            "Edita el nombre de un mazo existente", RenamesDeckAsync);
        yield return new TestCase("TC-4.2", Story, TestType.Negative,
            "Rechaza dejar el nombre vacio al editar", RejectsEmptyNameAsync);
        yield return new TestCase("TC-4.3", Story, TestType.Boundary,
            "Guarda un nombre de 100 caracteres y rechaza uno de 101", NameLengthBoundaryAsync);
    }

    private static async Task RenamesDeckAsync(TestContext context)
    {
        var (decks, original) = await OpenWithDeckAsync(context);
        var newName = TestData.UniqueDeckName();

        var dialog = decks.Edit(original);
        Check.Equal(original, dialog.NameValue, "Nombre actual en el formulario");

        dialog.Save(newName);
        decks.WaitDeckPresent(newName);

        Check.False(decks.HasDeck(original), "El nombre anterior ya no esta en la lista");

        var saved = await context.GetDecksAsync();
        Check.Equal(1, saved.Count, "Mazos en la API");
        Check.Equal(newName, saved[0].Name, "Nombre en la API");
    }

    private static async Task RejectsEmptyNameAsync(TestContext context)
    {
        var (decks, original) = await OpenWithDeckAsync(context);

        var dialog = decks.Edit(original);
        dialog.Fill("");
        dialog.Submit();

        Check.Equal("El nombre es obligatorio", dialog.WaitNameError(), "Error del nombre");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        Check.True(decks.HasDeck(original), "La lista conserva el nombre anterior");

        var saved = await context.GetDecksAsync();
        Check.Equal(original, saved[0].Name, "Nombre en la API");
    }

    private static async Task NameLengthBoundaryAsync(TestContext context)
    {
        var (decks, original) = await OpenWithDeckAsync(context);
        var maxName = TestData.Text(100);

        decks.Edit(original).Save(maxName);
        decks.WaitDeckPresent(maxName);

        var dialog = decks.Edit(maxName);
        dialog.Fill(TestData.Text(101));
        dialog.Submit();

        Check.NotEmpty(dialog.WaitNameError(), "Error del nombre de 101");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        Check.True(decks.HasDeck(maxName), "La lista conserva el nombre de 100");

        var saved = await context.GetDecksAsync();
        Check.Equal(maxName, saved[0].Name, "Nombre en la API");
    }

    // El mazo se crea por la API para que el caso pruebe solo la edicion
    private static async Task<(DecksPage Decks, string DeckName)> OpenWithDeckAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();
        context.SignIn("/");

        var decks = new DecksPage(context.Driver, context.Settings).WaitLoaded();
        decks.WaitDeckPresent(deck.Name);
        return (decks, deck.Name);
    }
}
