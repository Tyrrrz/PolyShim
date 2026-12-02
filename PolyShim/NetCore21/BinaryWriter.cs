#nullable enable

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal static class MemberPolyfills_NetCore21_BinaryWriter
{
    extension(BinaryWriter writer)
    {
        // https://learn.microsoft.com/dotnet/api/system.io.binarywriter.write#system-io-binarywriter-write(system-readonlyspan((system-byte)))
        public void Write(ReadOnlySpan<byte> buffer)
        {
            var bufferArray = buffer.ToArray();
            writer.Write(bufferArray, 0, bufferArray.Length);
        }

        // https://learn.microsoft.com/dotnet/api/system.io.binarywriter.write#system-io-binarywriter-write(system-readonlyspan((system-char)))
        public void Write(ReadOnlySpan<char> buffer)
        {
            var bufferArray = buffer.ToArray();
            writer.Write(bufferArray, 0, bufferArray.Length);
        }
    }
}
