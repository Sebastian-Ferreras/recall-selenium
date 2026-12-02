namespace Recall.E2E.Framework.Data;

public static class TestData
{
    private const string Letters = "abcdefghijklmnopqrstuvwxyz0123456789";

    public const string Password = "Prueba2026!";

    public static string UniqueUserName() => $"e2e_{Stamp()}{RandomLetters(4)}";

    public static string UniqueDeckName() => $"Mazo {Stamp()}{RandomLetters(4)}";

    public static string Text(int length) => new('a', length);

    private static string Stamp() => DateTime.Now.ToString("yyMMddHHmmssfff");

    private static string RandomLetters(int count) =>
        string.Create(count, 0, static (span, _) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = Letters[Random.Shared.Next(Letters.Length)];
            }
        });
}
