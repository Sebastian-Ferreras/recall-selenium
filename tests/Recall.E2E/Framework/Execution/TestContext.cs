using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Recall.E2E.Framework.Config;
using Recall.E2E.Framework.Data;

namespace Recall.E2E.Framework.Execution;

public class TestContext(IWebDriver driver, TestSettings settings, ApiClient api) : IAsyncDisposable
{
    public IWebDriver Driver { get; } = driver;
    public TestSettings Settings { get; } = settings;
    public ApiClient Api { get; } = api;
    public string? UserName { get; private set; }
    public string? Token { get; private set; }

    public async Task<AuthResponse> CreateUserAsync()
    {
        var userName = TestData.UniqueUserName();
        var session = await Api.RegisterAsync(userName, TestData.Password);
        UserName = session.UserName;
        Token = session.Token;
        return session;
    }

    public Task<DeckResponse> CreateDeckAsync(string? name = null, string? description = null) =>
        Api.CreateDeckAsync(RequireToken(), name ?? TestData.UniqueDeckName(), description);

    public Task<CardResponse> CreateCardAsync(int deckId, string question, string answer) =>
        Api.CreateCardAsync(RequireToken(), deckId, question, answer);

    public Task<IReadOnlyList<DeckResponse>> GetDecksAsync() => Api.GetDecksAsync(RequireToken());

    public void SignIn(string path)
    {
        var token = Token ?? throw new InvalidOperationException("Primero hay que llamar a CreateUserAsync");

        // sessionStorage es por origen, asi que hay que abrir una pagina de la app antes de escribirlo
        Driver.Navigate().GoToUrl(Settings.BaseUrl + "/login.html");
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "sessionStorage.setItem('recall-token', arguments[0]); sessionStorage.setItem('recall-user', arguments[1]);",
            token, UserName);

        Driver.Navigate().GoToUrl(Settings.BaseUrl + path);
        var expectedPath = path.Split('?')[0];
        new WebDriverWait(Driver, Settings.DefaultWait).Until(d => new Uri(d.Url).AbsolutePath == expectedPath);
    }

    public async Task CleanupAsync()
    {
        if (Token is null)
        {
            return;
        }

        // Borrar el mazo se lleva sus tarjetas por la cascada
        foreach (var deck in await Api.GetDecksAsync(Token))
        {
            await Api.DeleteDeckAsync(Token, deck.Id);
        }
    }

    public ValueTask DisposeAsync()
    {
        Driver.Quit();
        return ValueTask.CompletedTask;
    }

    private string RequireToken() =>
        Token ?? throw new InvalidOperationException("Primero hay que llamar a CreateUserAsync");
}
