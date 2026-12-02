namespace Recall.E2E.Framework.Data;

public record AuthRequest(string UserName, string Password);

public record AuthResponse(string Token, string UserName, DateTime ExpiresAt);

public record DeckRequest(string Name, string? Description);

public record DeckResponse(int Id, string Name, string? Description, int CardCount, DateTime CreatedAt);

public record CardRequest(string Question, string Answer);

public record CardResponse(int Id, int DeckId, string Question, string Answer);
