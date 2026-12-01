using System.IO;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore21;

public class PathTests
{
    [Test]
    public void IsPathFullyQualified_Test()
    {
        // Act & assert
#if PLATFORM_WINDOWS
        Path.IsPathFullyQualified(@"C:\Folder\File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"C:/Folder/File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"\\Server\Share\File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"//Server/Share/File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"\\?\C:\Folder\File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"//?/C:/Folder/File.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"C:Folder\File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"C:Folder/File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"Folder\File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"Folder/File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"\Folder\File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"/Folder/File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@".\Folder\File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"./Folder/File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"..\Folder\File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"../Folder/File.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"\").Should().BeFalse();
        Path.IsPathFullyQualified(@"/").Should().BeFalse();
        Path.IsPathFullyQualified(@"").Should().BeFalse();
#else
        Path.IsPathFullyQualified(@"/home/user/directory/file.txt").Should().BeTrue();
        Path.IsPathFullyQualified(@"/").Should().BeTrue();
        Path.IsPathFullyQualified(@"home/user/directory/file.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"./directory/file.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"../directory/file.txt").Should().BeFalse();
        Path.IsPathFullyQualified(@"").Should().BeFalse();
#endif
    }
}
