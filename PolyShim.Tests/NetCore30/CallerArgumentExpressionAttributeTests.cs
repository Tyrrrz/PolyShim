using System.Runtime.CompilerServices;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore30;

public class CallerArgumentExpressionAttributeTests
{
    private static string? TestMethod(
        bool condition,
        [CallerArgumentExpression("condition")] string? expression = null
    ) => expression;

    [Test]
    public void Initialization_Test()
    {
        // Act
        var result = TestMethod(1 + 1 == 4 - 2);

        // Assert
        result.Should().Be("1 + 1 == 4 - 2");
    }
}
