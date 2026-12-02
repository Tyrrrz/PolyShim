using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class TypeTests
{
    [Test]
    public void GetNullableUnderlyingType_Test()
    {
        // Act & assert
        typeof(int?).GetNullableUnderlyingType().Should().Be(typeof(int));
        typeof(int).GetNullableUnderlyingType().Should().BeNull();
    }
}
