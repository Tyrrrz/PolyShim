using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class UriTests
{
    [Test]
    public void UriSchemeData_Test()
    {
        // Act & assert
        Uri.UriSchemeData.Should().Be("data");
    }
}
