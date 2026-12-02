using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu3CreateDeckCases
{
    private const string Story = "HU-3";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-3.1", Story, TestType.HappyPath,
            "Crea un mazo con nombre y descripcion validos", CreatesDeckAsync);
        yield return new TestCase("TC-3.2", Story, TestType.Negative,
            "Rechaza un mazo con el nombre vacio", RejectsEmptyNameAsync);
        yield return new TestCase("TC-3.3", Story, TestType.Boundary,
            "Crea un mazo de 100 caracteres y rechaza uno de 101", NameLengthBoundaryAsync);
    }

    private static async Task CreatesDeckAsync(TestContext context)
    {
        var decks = await OpenDecksAsync(context);
        var name = TestData.UniqueDeckName();
        const string description = "Vocabulario basico";

        decks.NewDeck().Save(name, description);
        decks.WaitDeckPresent(name);

        Check.Equal("0 tarjetas", decks.CardCountText(name), "Tarjetas del mazo nuevo");

        var saved = await context.GetDecksAsync();
        Check.Equal(1, saved.Count, "Mazos en la API");
        Check.Equal(name, saved[0].Name, "Nombre en la API");
        Check.Equal(description, saved[0].Description, "Descripcion en la API");
    }

    private static async Task RejectsEmptyNameAsync(TestContext context)
    {
        var decks = await OpenDecksAsync(context);
        var dialog = decks.NewDeck();

        dialog.Fill("");
        dialog.Submit();

        Check.Equal("El nombre es obligatorio", dialog.WaitNameError(), "Error del nombre");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        Check.Equal(0, (await context.GetDecksAsync()).Count, "Mazos en la API");
    }

    private static async Task NameLengthBoundaryAsync(TestContext context)
    {
        var decks = await OpenDecksAsync(context);
        var maxName = TestData.Text(100);

        decks.NewDeck().Save(maxName);
        decks.WaitDeckPresent(maxName);

        // Sin maxlength en el campo el caracter 101 llega a la API y ella lo rechaza
        var dialog = decks.NewDeck();
        dialog.Fill(TestData.Text(101));
        dialog.Submit();

        Check.NotEmpty(dialog.WaitNameError(), "Error del nombre de 101");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        var saved = await context.GetDecksAsync();
        Check.Equal(1, saved.Count, "Mazos en la API");
        Check.Equal(100, saved[0].Name.Length, "Largo del nombre guardado");
    }

    private static async Task<DecksPage> OpenDecksAsync(TestContext context)
    {
        await context.CreateUserAsync();
        context.SignIn("/");
        return new DecksPage(context.Driver, context.Settings).WaitLoaded();
    }
}
