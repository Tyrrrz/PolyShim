using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net80;

public class ObjectDisposedExceptionTests
{
    [Test]
    public void ThrowIf_Type_NotDisposed_Test()
    {
        // Act & assert (should not throw)
        ObjectDisposedException.ThrowIf(false, this.GetType());
    }

    [Test]
    public void ThrowIf_Type_Disposed_Test()
    {
        // Act
        var act = () => ObjectDisposedException.ThrowIf(true, this.GetType());

        // Assert
        act.Should().Throw<ObjectDisposedException>();
    }

    [Test]
    public void ThrowIf_Object_NotDisposed_Test()
    {
        // Act & assert (should not throw)
        ObjectDisposedException.ThrowIf(false, this);
    }

    [Test]
    public void ThrowIf_Object_Disposed_Test()
    {
        // Act
        var act = () => ObjectDisposedException.ThrowIf(true, this);

        // Assert
        act.Should().Throw<ObjectDisposedException>();
    }
}
