#nullable enable

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;

#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal static class MemberPolyfills_NetCore30_TextWriter
{
    extension(TextWriter writer)
    {
        // Task infrastructure is required for async method support
#if FEATURE_TASK
        // https://learn.microsoft.com/dotnet/api/system.io.textwriter.disposeasync
        public async ValueTask DisposeAsync()
        {
            if (writer is IAsyncDisposable asyncDisposable)
            {
                await asyncDisposable.DisposeAsync();
                return;
            }

            try
            {
                await writer.FlushAsync();
            }
            finally
            {
                writer.Dispose();
            }
        }
#endif
    }
}
