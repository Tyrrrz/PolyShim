using System.Linq;
using System.Text.RegularExpressions;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore20;

public class MatchCollectionTests
{
    [Test]
    public void AsEnumerable_Test()
    {
        // Arrange
        var matches = Regex.Matches("a b c", @"\w+");

        // Act
        var enumerable = matches.AsEnumerable();

        // Assert
        enumerable.Should().Equal(matches.Cast<Match>());
    }

    [Test]
    public void ToArray_Test()
    {
        // Arrange
        var matches = Regex.Matches("a b c", @"\w+");

        // Act
        var array = matches.ToArray();

        // Assert
        array.Should().Equal(matches.Cast<Match>());
    }
}
