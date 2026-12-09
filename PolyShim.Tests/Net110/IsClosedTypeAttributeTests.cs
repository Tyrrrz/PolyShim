using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class IsClosedTypeAttributeTests
{
    private closed class Shape;

    private sealed class Circle : Shape;

    private sealed class Square : Shape;

    [Test]
    public void Initialization_Test()
    {
        // Act
        var shapes = new Shape[] { new Circle(), new Square() };

        // Assert
        shapes.Should().HaveCount(2);
    }
}
