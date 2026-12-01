#if !FEATURE_ASYNCINTERFACES
#if FEATURE_TASK
#nullable enable

using System.Threading.Tasks;

namespace System;

// https://learn.microsoft.com/dotnet/api/system.iasyncdisposable
internal interface IAsyncDisposable
{
    ValueTask DisposeAsync();
}
#endif
#endif
