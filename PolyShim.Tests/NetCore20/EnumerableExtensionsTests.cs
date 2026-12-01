using System.Linq;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore20;

public class EnumerableExtensionsTests
{
    [Test]
    public void SkipLast_Test()
    {
        // Arrange
        var source = new[] { 1, 2, 3, 4, 5 };

        // Act & assert
        source.SkipLast(3).Should().Equal(1, 2);
    }

    [Test]
    public void TakeLast_Test()
    {
        // Arrange
        var source = new[] { 1, 2, 3, 4, 5 };

        // Act & assert
        source.TakeLast(3).Should().Equal(3, 4, 5);
    }

    [Test]
    public void ToHashSet_Test()
    {
        // Arrange
        var source = new[] { 1, 2, 2, 3, 3, 3, 4, 4, 4, 5 };

        // Act & assert
        source.ToHashSet().Should().Equal(1, 2, 3, 4, 5);
    }
}
