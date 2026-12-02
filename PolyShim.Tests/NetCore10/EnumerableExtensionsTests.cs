using System.Linq;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore10;

public class EnumerableExtensionsTests
{
    [Test]
    public void Append_Test()
    {
        // Arrange
        var source = new[] { 1, 2, 3 };

        // Act & assert
        source.Append(4).Should().Equal(1, 2, 3, 4);
    }

    [Test]
    public void Prepend_Test()
    {
        // Arrange
        var source = new[] { 1, 2, 3 };

        // Act & assert
        source.Prepend(0).Should().Equal(0, 1, 2, 3);
    }
}
