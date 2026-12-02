using System.Diagnostics.CodeAnalysis;
using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class StringSyntaxAttributeTests
{
    [Test]
    public void Constants_Test()
    {
        // Act & assert
        StringSyntaxAttribute.CSharp.Should().Be("C#");
        StringSyntaxAttribute.FSharp.Should().Be("F#");
        StringSyntaxAttribute.VisualBasic.Should().Be("Visual Basic");
    }

#if !NET7_0_OR_GREATER || NET11_0_OR_GREATER
    private static void CSharpSyntax([StringSyntax(StringSyntaxAttribute.CSharp)] string syntax) { }

    [Test]
    public void ConstantCanBeUsedInAttribute_Test()
    {
        // Act & assert
        typeof(StringSyntaxAttributeTests)
            .GetMethod(
                nameof(CSharpSyntax),
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static
            )!
            .GetParameters()[0]
            .GetCustomAttributes(typeof(StringSyntaxAttribute), false)
            .Should()
            .ContainSingle();
    }
#endif
}
