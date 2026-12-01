using System.Linq;
using AwesomeAssertions;

namespace PolyShim.Tests.Net70;

public class EnumerableExtensionsTests
{
    [Test]
    public void Order_Test()
    {
        // Arrange
        var source = new[] { 42, 13, 69, 17 };

        // Act & assert
        source.Order().Should().Equal(13, 17, 42, 69);
    }

    [Test]
    public void OrderDescending_Test()
    {
        // Arrange
        var source = new[] { 42, 13, 69, 17 };

        // Act & assert
        source.OrderDescending().Should().Equal(69, 42, 17, 13);
    }
}
