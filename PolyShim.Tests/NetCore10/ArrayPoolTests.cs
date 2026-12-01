using System;
using System.Buffers;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore10;

public class ArrayPoolTests
{
    [Test]
    public void Rent_Test()
    {
        // Act
        var array = ArrayPool<int>.Shared.Rent(10);

        // Assert
        array.Length.Should().BeGreaterThanOrEqualTo(10);
    }

    [Test]
    public void Rent_NegativeLength_Test()
    {
        // Act & assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArrayPool<int>.Shared.Rent(-1));
    }

    [Test]
    public void Rent_SmallerThanCached_Test()
    {
        // Arrange
        var pool = ArrayPool<byte>.Shared;
        var large = pool.Rent(64);

        // Act
        pool.Return(large);
        var smaller = pool.Rent(8);

        // Assert
        smaller.Length.Should().BeGreaterThanOrEqualTo(8);
    }

    [Test]
    public void Rent_LargerThanCached_Test()
    {
        // Arrange
        var pool = ArrayPool<byte>.Shared;
        var small = pool.Rent(4);

        // Act
        pool.Return(small);
        var larger = pool.Rent(256);

        // Assert
        larger.Length.Should().BeGreaterThanOrEqualTo(256);
    }
}
