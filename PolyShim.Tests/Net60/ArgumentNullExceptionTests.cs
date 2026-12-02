using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net60;

public class ArgumentNullExceptionTests
{
    [Test]
    public void ThrowIfNull_Test()
    {
        // Arrange
        const string notNullValue = "Hello, World!";
        const string? nullValue = null;

        // Act & assert
        ArgumentNullException.ThrowIfNull(notNullValue);

        var ex = Assert.ThrowsExactly<ArgumentNullException>(() =>
            ArgumentNullException.ThrowIfNull(nullValue)
        );

        ex.ParamName.Should().Be(nameof(nullValue));
    }
}
