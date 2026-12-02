using OpenQA.Selenium;
using Recall.E2E.Framework.Config;
using Recall.E2E.Pages.Dialogs;

namespace Recall.E2E.Pages;

public class DecksPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    public HeaderBar Header { get; } = new(driver, settings);

    public DecksPage Open()
    {
        Open("/");
        return WaitLoaded();
    }

    // Los contenedores arrancan ocultos, asi que se espera el resultado y no el fin del esqueleto
    public DecksPage WaitLoaded()
    {
        Wait.Until(d => IsVisible("empty") || IsVisible("error") || DeckCards(d).Count > 0);
        WaitHidden("loading");
        return this;
    }

    public IReadOnlyList<string> DeckNames =>
        Stable(() => (IReadOnlyList<string>)DeckCards(Driver).Select(NameOf).ToList());

    public bool HasDeck(string name) => FindCard(name) is not null;

    public string CardCountText(string name) => Stable(() => TextContent(RequireCard(name), "[data-count]"));

    public bool IsEmptyStateVisible => IsVisible("empty");

    public DecksPage WaitEmptyState()
    {
        WaitVisible("empty");
        return this;
    }

    public bool IsErrorVisible => IsVisible("error");

    public string WaitToast() => TextOf("toast-text");

    public DeckFormDialog NewDeck()
    {
        WaitLoaded();
        Click(IsVisible("new-deck") ? "new-deck" : "empty-new");
        return new DeckFormDialog(Driver, Settings).WaitOpen();
    }

    public DeckFormDialog Edit(string name)
    {
        Stable(() => RequireCard(name).FindElement(By.CssSelector("[data-action='edit']")).Click());
        return new DeckFormDialog(Driver, Settings).WaitOpen();
    }

    public ConfirmDialog Delete(string name)
    {
        Stable(() => RequireCard(name).FindElement(By.CssSelector("[data-action='delete']")).Click());
        return new ConfirmDialog(Driver, Settings).WaitOpen();
    }

    public DeckPage OpenDeck(string name)
    {
        Stable(() => RequireCard(name).FindElement(By.CssSelector("[data-link]")).Click());
        WaitForPath("/deck.html");
        return new DeckPage(Driver, Settings).WaitLoaded();
    }

    public void WaitDeckGone(string name) => Wait.Until(_ => !HasDeck(name));

    public void WaitDeckPresent(string name) => Wait.Until(_ => HasDeck(name));

    private static IReadOnlyCollection<IWebElement> DeckCards(IWebDriver driver) =>
        driver.FindElements(By.CssSelector("#grid > article"));

    // textContent porque line-clamp puede recortar el texto visible
    private static string TextContent(IWebElement root, string selector) =>
        (root.FindElement(By.CssSelector(selector)).GetAttribute("textContent") ?? "").Trim();

    private static string NameOf(IWebElement card) => TextContent(card, "[data-name]");

    private IWebElement? FindCard(string name) =>
        DeckCards(Driver).FirstOrDefault(card => NameOf(card) == name);

    private IWebElement RequireCard(string name) =>
        FindCard(name) ?? throw new NoSuchElementException($"No hay un mazo llamado '{name}'");
}
