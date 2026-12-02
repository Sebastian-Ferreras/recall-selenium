using Recall.E2E.Framework.Checks;
using Recall.E2E.Framework.Data;
using Recall.E2E.Framework.Execution;
using Recall.E2E.Framework.Model;
using Recall.E2E.Pages;

namespace Recall.E2E.Cases;

public static class Hu7EditDeleteCardCases
{
    private const string Story = "HU-7";
    private const string Question = "Hola";
    private const string Answer = "Hello";

    public static IEnumerable<TestCase> All()
    {
        yield return new TestCase("TC-7.1", Story, TestType.HappyPath,
            "Edita la respuesta de una tarjeta y luego la elimina", EditsAndDeletesCardAsync);
        yield return new TestCase("TC-7.2", Story, TestType.Negative,
            "Rechaza la edicion con la respuesta vacia", RejectsEmptyAnswerAsync);
        yield return new TestCase("TC-7.3", Story, TestType.Boundary,
            "Guarda una respuesta de 1000 caracteres y rechaza una de 1001", AnswerLengthBoundaryAsync);
    }

    private static async Task EditsAndDeletesCardAsync(TestContext context)
    {
        var (page, deckId) = await OpenDeckWithCardAsync(context);
        const string newAnswer = "Hi";

        var dialog = page.EditCard(Question);
        Check.Equal(Question, dialog.QuestionValue, "Pregunta actual en el dialogo");
        Check.Equal(Answer, dialog.AnswerValue, "Respuesta actual en el dialogo");

        dialog.Save(Question, newAnswer);
        page.WaitAnswer(Question, newAnswer);

        page.DeleteCard(Question).Confirm();
        page.WaitCardGone(Question);

        Check.True(page.IsEmptyStateVisible, "Estado vacio visible");
        Check.Equal(0, await CardCountAsync(context, deckId), "Tarjetas en la API");
    }

    private static async Task RejectsEmptyAnswerAsync(TestContext context)
    {
        var (page, deckId) = await OpenDeckWithCardAsync(context);
        var dialog = page.EditCard(Question);

        dialog.Fill(Question, "");
        dialog.Submit();

        Check.Equal("La respuesta es obligatoria", dialog.WaitAnswerError(), "Error de la respuesta");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();
        page.Open(deckId);

        Check.Equal(Answer, page.AnswerOf(Question), "Respuesta despues de recargar");
    }

    private static async Task AnswerLengthBoundaryAsync(TestContext context)
    {
        var (page, deckId) = await OpenDeckWithCardAsync(context);
        var maxAnswer = TestData.Text(1000);

        page.EditCard(Question).Save(Question, maxAnswer);
        page.WaitAnswer(Question, maxAnswer);

        // Sin maxlength en el campo el caracter 1001 llega a la API y ella lo rechaza
        var dialog = page.EditCard(Question);
        dialog.Fill(Question, TestData.Text(1001));
        dialog.Submit();

        Check.NotEmpty(dialog.WaitAnswerError(), "Error de la respuesta de 1001");
        Check.True(dialog.IsOpen, "El dialogo sigue abierto");

        dialog.Cancel();
        page.Open(deckId);

        Check.Equal(1000, page.AnswerOf(Question).Length, "Largo de la respuesta despues de recargar");
    }

    private static async Task<(DeckPage Page, int DeckId)> OpenDeckWithCardAsync(TestContext context)
    {
        await context.CreateUserAsync();
        var deck = await context.CreateDeckAsync();
        await context.CreateCardAsync(deck.Id, Question, Answer);
        context.SignIn($"/deck.html?id={deck.Id}");
        return (new DeckPage(context.Driver, context.Settings).WaitLoaded(), deck.Id);
    }

    private static async Task<int> CardCountAsync(TestContext context, int deckId) =>
        (await context.GetDecksAsync()).Single(d => d.Id == deckId).CardCount;
}
