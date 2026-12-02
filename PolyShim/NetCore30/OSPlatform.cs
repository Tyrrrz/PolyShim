#nullable enable

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal static class MemberPolyfills_NetCore30_OSPlatform
{
    extension(OSPlatform)
    {
        // https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.osplatform.freebsd
        public static OSPlatform FreeBSD => OSPlatform.Create("FreeBSD");
    }
}
