namespace Recall.E2E.Framework.Checks;

public class CheckFailedException(string message) : Exception(message);

public static class Check
{
    public static void True(bool condition, string? description = null)
    {
        if (!condition)
        {
            throw new CheckFailedException(Build("Se esperaba verdadero y fue falso", description));
        }
    }

    public static void False(bool condition, string? description = null)
    {
        if (condition)
        {
            throw new CheckFailedException(Build("Se esperaba falso y fue verdadero", description));
        }
    }

    public static void Equal<T>(T expected, T actual, string? description = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new CheckFailedException(Build($"Se esperaba <{Show(expected)}> y se obtuvo <{Show(actual)}>", description));
        }
    }

    public static void NotEqual<T>(T notExpected, T actual, string? description = null)
    {
        if (EqualityComparer<T>.Default.Equals(notExpected, actual))
        {
            throw new CheckFailedException(Build($"Se esperaba un valor distinto de <{Show(notExpected)}>", description));
        }
    }

    public static void Contains(string expectedPart, string? actual, string? description = null)
    {
        if (actual is null || !actual.Contains(expectedPart, StringComparison.Ordinal))
        {
            throw new CheckFailedException(Build($"Se esperaba que el texto contuviera <{expectedPart}> y fue <{Show(actual)}>", description));
        }
    }

    public static void NotEmpty(string? actual, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(actual))
        {
            throw new CheckFailedException(Build("Se esperaba un texto no vacio", description));
        }
    }

    public static void Fail(string message) => throw new CheckFailedException(message);

    private static string Show<T>(T? value) => value is null ? "null" : value.ToString() ?? "null";

    private static string Build(string message, string? description) =>
        string.IsNullOrWhiteSpace(description) ? message : $"{description}: {message}";
}
