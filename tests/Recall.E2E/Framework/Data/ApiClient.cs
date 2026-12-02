using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Recall.E2E.Framework.Data;

public class ApiException(int statusCode, string method, string path, string body)
    : Exception($"{method} {path} respondio {statusCode}: {body}")
{
    public int StatusCode { get; } = statusCode;
}

public class ApiClient(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<AuthResponse> RegisterAsync(string userName, string password, CancellationToken ct = default) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "/api/auth/register", null, new AuthRequest(userName, password), ct);

    public Task<AuthResponse> LoginAsync(string userName, string password, CancellationToken ct = default) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "/api/auth/login", null, new AuthRequest(userName, password), ct);

    public Task<DeckResponse> CreateDeckAsync(string token, string name, string? description = null,
        CancellationToken ct = default) =>
        SendAsync<DeckResponse>(HttpMethod.Post, "/api/decks", token, new DeckRequest(name, description), ct);

    public async Task<IReadOnlyList<DeckResponse>> GetDecksAsync(string token, CancellationToken ct = default) =>
        await SendAsync<List<DeckResponse>>(HttpMethod.Get, "/api/decks", token, null, ct);

    public Task DeleteDeckAsync(string token, int deckId, CancellationToken ct = default) =>
        SendAsync<object>(HttpMethod.Delete, $"/api/decks/{deckId}", token, null, ct);

    public Task<CardResponse> CreateCardAsync(string token, int deckId, string question, string answer,
        CancellationToken ct = default) =>
        SendAsync<CardResponse>(HttpMethod.Post, $"/api/decks/{deckId}/cards", token,
            new CardRequest(question, answer), ct);

    private async Task<T> SendAsync<T>(HttpMethod method, string path, string? token, object? body,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: JsonOptions);
        }

        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var text = await response.Content.ReadAsStringAsync(ct);
            throw new ApiException((int)response.StatusCode, method.Method, path, text);
        }

        // Los 204 no traen cuerpo y nadie lee ese resultado
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
        {
            return default!;
        }
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct))!;
    }
}
