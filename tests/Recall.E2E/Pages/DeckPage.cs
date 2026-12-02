using OpenQA.Selenium;
using Recall.E2E.Framework.Config;
using Recall.E2E.Pages.Dialogs;

namespace Recall.E2E.Pages;

public class DeckPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public HeaderBar Header { get; } = new(driver, settings);

    public DeckPage Open(int id)
    {
        Open($"/deck.html?id={id}");
        return WaitLoaded();
    }

    // Los contenedores arrancan ocultos, asi que se espera el resultado y no el fin del esqueleto
    public DeckPage WaitLoaded()
    {
        Wait.Until(d => IsVisible("empty") || IsVisible("error") || IsVisible("missing") || CardItems(d).Count > 0);
        WaitHidden("loading");
        return this;
    }

    public string Title => (Find("title").GetAttribute("textContent") ?? "").Trim();

    public string CountBadgeText => TextOf("count-badge");

    public IReadOnlyList<string> Questions =>
        Stable(() => (IReadOnlyList<string>)CardItems(Driver).Select(card => TextContent(card, "[data-q]")).ToList());

    public bool HasCard(string question) => FindCard(question) is not null;

    // La respuesta esta en el DOM aunque la cara este girada, por eso se lee sin voltear
    public string AnswerOf(string question) => Stable(() => TextContent(RequireCard(question), "[data-a]"));

    public bool IsEmptyStateVisible => IsVisible("empty");

    public bool IsNotFound => IsVisible("missing");

    public bool IsErrorVisible => IsVisible("error");

    public string WaitToast() => TextOf("toast-text");

    public CardFormDialog NewCard()
    {
        WaitLoaded();
        Click(IsVisible("new-card") ? "new-card" : "empty-new");
        return new CardFormDialog(Driver, Settings).WaitOpen();
    }

    public CardFormDialog EditCard(string question)
    {
        Stable(() => RequireCard(question).FindElement(By.CssSelector("[data-action='edit']")).Click());
        return new CardFormDialog(Driver, Settings).WaitOpen();
    }

    public ConfirmDialog DeleteCard(string question)
    {
        Stable(() => RequireCard(question).FindElement(By.CssSelector("[data-action='delete']")).Click());
        return new ConfirmDialog(Driver, Settings).WaitOpen();
    }

    public DeckFormDialog EditDeck()
    {
        WaitLoaded();
        Click("edit-deck");
        return new DeckFormDialog(Driver, Settings).WaitOpen();
    }

    public void WaitCardGone(string question) => Wait.Until(_ => !HasCard(question));

    public void WaitCardPresent(string question) => Wait.Until(_ => HasCard(question));

    public void WaitAnswer(string question, string answer) =>
        Wait.Until(_ => FindCard(question) is { } card && TextContent(card, "[data-a]") == answer);

    private static IReadOnlyCollection<IWebElement> CardItems(IWebDriver driver) =>
        driver.FindElements(By.CssSelector("#grid > article"));

    // textContent porque line-clamp puede recortar el texto visible
    private static string TextContent(IWebElement root, string selector) =>
        (root.FindElement(By.CssSelector(selector)).GetAttribute("textContent") ?? "").Trim();

    private IWebElement? FindCard(string question) =>
        CardItems(Driver).FirstOrDefault(card => TextContent(card, "[data-q]") == question);

    private IWebElement RequireCard(string question) =>
        FindCard(question) ?? throw new NoSuchElementException($"No hay una tarjeta con la pregunta '{question}'");
}
