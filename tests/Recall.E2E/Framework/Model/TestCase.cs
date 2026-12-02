using Recall.E2E.Framework.Execution;

namespace Recall.E2E.Framework.Model;

public enum TestType
{
    HappyPath,
    Negative,
    Boundary
}

public static class TestTypeExtensions
{
    public static string Label(this TestType type) => type switch
    {
        TestType.HappyPath => "Camino feliz",
        TestType.Negative => "Negativa",
        TestType.Boundary => "Limites",
        _ => type.ToString()
    };
}

public record TestCase(string Id, string Story, TestType Type, string Name, Func<TestContext, Task> Run);
