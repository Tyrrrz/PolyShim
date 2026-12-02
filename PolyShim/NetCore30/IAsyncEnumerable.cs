#if !FEATURE_ASYNCINTERFACES
#if FEATURE_TASK
#nullable enable

using System.Threading;

namespace System.Collections.Generic;

// https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1
internal interface IAsyncEnumerable<out T>
{
    IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default);
}
#endif
#endif
