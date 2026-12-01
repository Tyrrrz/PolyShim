using System;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore20;

public class EnumTests
{
    [Test]
    public void Parse_Test()
    {
        // Act & assert
        Enum.Parse<DayOfWeek>("Friday").Should().Be(DayOfWeek.Friday);
        Enum.Parse<DayOfWeek>("friday", true).Should().Be(DayOfWeek.Friday);
        Assert.ThrowsExactly<ArgumentException>(() => Enum.Parse<DayOfWeek>("Moonday"));
        Assert.ThrowsExactly<ArgumentException>(() => Enum.Parse<DayOfWeek>("friday", false));
    }
}
