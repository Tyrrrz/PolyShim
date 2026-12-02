using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net70;

public class ArgumentExceptionTests
{
    [Test]
    public void ThrowIfNullOrEmpty_Test()
    {
        // Arrange
        const string notEmptyValue = "Hello, World!";
        const string emptyValue = "";
        const string? nullValue = null;

        // Act & assert
        ArgumentException.ThrowIfNullOrEmpty(notEmptyValue);

        var ex1 = Assert.ThrowsExactly<ArgumentException>(() =>
            ArgumentException.ThrowIfNullOrEmpty(emptyValue)
        );

        ex1.ParamName.Should().Be(nameof(emptyValue));

        var ex2 = Assert.ThrowsExactly<ArgumentNullException>(() =>
            ArgumentException.ThrowIfNullOrEmpty(nullValue)
        );

        ex2.ParamName.Should().Be(nameof(nullValue));
    }
}
