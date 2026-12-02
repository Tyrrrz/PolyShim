using System.Collections;
using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class BitArrayTests
{
    [Test]
    public void PopCount_Test()
    {
        // Arrange
        var bits = new BitArray(new[] { true, false, true, true });

        // Act & assert
        bits.PopCount().Should().Be(3);
    }

    [Test]
    public void PopCount_Empty_Test()
    {
        // Arrange
        var bits = new BitArray(0);

        // Act & assert
        bits.PopCount().Should().Be(0);
    }
}
