using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net70;

public class TimeSpanTests
{
    [Test]
    public void FromMicroseconds_Test()
    {
        // Act & assert
        TimeSpan.FromMicroseconds(1_000_000).Should().Be(TimeSpan.FromSeconds(1));
        TimeSpan.FromMicroseconds(500).Should().Be(TimeSpan.FromTicks(5_000));
        TimeSpan.FromMicroseconds(0).Should().Be(TimeSpan.Zero);
    }
}
