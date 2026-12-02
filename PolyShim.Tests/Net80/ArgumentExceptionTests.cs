using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net80;

public class ArgumentExceptionTests
{
    [Test]
    public void ThrowIfNullOrWhiteSpace_Test()
    {
        // Arrange
        const string notWhiteSpaceValue = "Hello, World!";
        const string whiteSpaceValue = "   ";
        const string? nullValue = null;

        // Act & assert
        ArgumentException.ThrowIfNullOrWhiteSpace(notWhiteSpaceValue);

        var ex1 = Assert.ThrowsExactly<ArgumentException>(() =>
            ArgumentException.ThrowIfNullOrWhiteSpace(whiteSpaceValue)
        );

        ex1.ParamName.Should().Be(nameof(whiteSpaceValue));

        var ex2 = Assert.ThrowsExactly<ArgumentNullException>(() =>
            ArgumentException.ThrowIfNullOrWhiteSpace(nullValue)
        );

        ex2.ParamName.Should().Be(nameof(nullValue));
    }
}
