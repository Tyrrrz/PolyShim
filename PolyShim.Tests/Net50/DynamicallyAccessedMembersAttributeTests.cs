using System.Diagnostics.CodeAnalysis;

namespace PolyShim.Tests.Net50;

file class MyClass
{
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public void Foo() { }
}

public class DynamicallyAccessedMembersAttributeTests
{
    [Test]
    public void Initialization_Test()
    {
        // Arrange
        var instance = new MyClass();

        // Act & assert
        instance.GetType().GetMethod(nameof(MyClass.Foo))!.Invoke(instance, null);
    }
}
