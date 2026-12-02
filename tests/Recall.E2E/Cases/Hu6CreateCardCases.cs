using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu6CreateCardCases
{
    private const string Story = "HU-6";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-6.1", Story, TestType.HappyPath,
            "Crea una tarjeta con pregunta y respuesta validas", CreatesCardAsync);
        yield return new TestCase("TC-6.2", Story, TestType.Negative,
            "Rechaza una tarjeta con la pregunta vacia", RejectsEmptyQuestionAsync);
        yield return new TestCase("TC-6.3", Story, TestType.Boundary,
            "Crea una pregunta de 500 caracteres y rechaza una de 501", QuestionLengthBoundaryAsync);
    }

    private static async Task CreatesCardAsync(TestContext context)
    {
        var (page, deckId) = await OpenEmptyDeckAsync(context);
        const string question = "Hola";
        const string answer = "Hello";

        page.NewCard().Save(question, answer);
        page.WaitCardPresent(question);

        Check.Equal(answer, page.AnswerOf(question), "Respuesta de la tarjeta");
        Check.Equal("1 tarjeta", page.CountBadgeText, "Contador del mazo");
        Check.Equal(1, await CardCountAsync(context, deckId), "Tarjetas en la API");
    }

    private static async Task RejectsEmptyQuestionAsync(TestContext context)
    {
        var (page, deckId) = await OpenEmptyDeckAsync(context);
        var dialog = page.NewCard();

        dialog.Fill("", "Hello");
        dialog.Submit();

        Check.Equal("La pregunta es obligatoria", dialog.WaitQuestionError(), "Error de la pregunta");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        Check.True(page.IsEmptyStateVisible, "Estado vacio visible");
        Check.Equal(0, await CardCountAsync(context, deckId), "Tarjetas en la API");
    }

    private static async Task QuestionLengthBoundaryAsync(TestContext context)
    {
        var (page, deckId) = await OpenEmptyDeckAsync(context);
        var maxQuestion = TestData.Text(500);

        page.NewCard().Save(maxQuestion, "Respuesta");
        page.WaitCardPresent(maxQuestion);

        // Sin maxlength en el campo el caracter 501 llega a la API y ella lo rechaza
        var dialog = page.NewCard();
        dialog.Fill(TestData.Text(501), "Respuesta");
        dialog.Submit();

        Check.NotEmpty(dialog.WaitQuestionError(), "Error de la pregunta de 501");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();

        Check.Equal(1, await CardCountAsync(context, deckId), "Tarjetas en la API");
    }

    private static async Task<(DeckPage Page, int DeckId)> OpenEmptyDeckAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();
        context.SignIn($"/deck.html?id={deck.Id}");
        return (new DeckPage(context.Driver, context.Settings).WaitLoaded(), deck.Id);
    }

    private static async Task<int> CardCountAsync(TestContext context, int deckId) =>
        (await context.GetDecksAsync()).Single(d => d.Id == deckId).CardCount;
}
