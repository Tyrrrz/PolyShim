using System;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore21;

public class StringTests
{
    [Test]
    public void Contains_Char_Test()
    {
        // Arrange
        const string str = "abc";

        // Act & assert
        str.Contains('B', StringComparison.OrdinalIgnoreCase).Should().BeTrue();
        str.Contains('B', StringComparison.Ordinal).Should().BeFalse();
    }

    [Test]
    public void Contains_String_Test()
    {
        // Arrange
        const string str = "abc";

        // Act & assert
        str.Contains("B", StringComparison.OrdinalIgnoreCase).Should().BeTrue();
        str.Contains("B", StringComparison.Ordinal).Should().BeFalse();
    }

    [Test]
    public void Create_Test()
    {
        // Act & assert
        string.Create(5, 'x', (span, c) =>
            {
                for (var i = 0; i < span.Length; i++)
                    span[i] = c;
            })
            .Should()
            .Be("xxxxx");
    }

    [Test]
    public void Create_Empty_Test()
    {
        // Act & assert
        string.Create(0, 0, (_, _) => { }).Should().Be(string.Empty);
    }

    [Test]
    public void Create_NegativeLength_Test()
    {
        // Act & assert
        var act = () => string.Create(-1, 0, (_, _) => { });
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Create_NullAction_Test()
    {
        // Act & assert
        var act = () => string.Create(5, 0, null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
