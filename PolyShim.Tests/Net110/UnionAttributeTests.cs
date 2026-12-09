using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class UnionAttributeTests
{
    private union Pet(string, int);

    [Test]
    public void Initialization_Test()
    {
        // Act
        Pet pet = "hello world";

        // Assert
        pet.Value.Should().Be("hello world");
    }
}
