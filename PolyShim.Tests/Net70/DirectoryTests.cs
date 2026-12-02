using System.IO;
using System.Runtime.Versioning;
using AwesomeAssertions;
using TUnit.Core.Enums;

namespace PolyShim.Tests.Net70;

public class DirectoryTests
{
    [Test]
    [ExcludeOn(OS.Windows)]
    [UnsupportedOSPlatform("windows")]
    public void CreateDirectory_UnixFileMode_Test()
    {
        // Arrange
        var tempDirPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        try
        {
            var expectedMode =
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

            // Act
            var info = Directory.CreateDirectory(tempDirPath, expectedMode);

            // Assert
            info.Should().NotBeNull();
            info.Exists.Should().BeTrue();
            File.GetUnixFileMode(tempDirPath).Should().Be(expectedMode);
        }
        finally
        {
            if (Directory.Exists(tempDirPath))
                Directory.Delete(tempDirPath);
        }
    }

    [Test]
    public void CreateTempSubdirectory_Test()
    {
        // Act
        var info = Directory.CreateTempSubdirectory();

        try
        {
            // Assert
            info.Should().NotBeNull();
            info.Exists.Should().BeTrue();
            info.FullName.Should()
                .StartWith(Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar));
        }
        finally
        {
            if (Directory.Exists(info.FullName))
                Directory.Delete(info.FullName);
        }
    }

    [Test]
    public void CreateTempSubdirectory_Prefix_Test()
    {
        // Arrange
        const string prefix = "polyshim-";

        // Act
        var info = Directory.CreateTempSubdirectory(prefix);

        try
        {
            // Assert
            info.Should().NotBeNull();
            info.Exists.Should().BeTrue();
            info.Name.Should().StartWith(prefix);
        }
        finally
        {
            if (Directory.Exists(info.FullName))
                Directory.Delete(info.FullName);
        }
    }
}
