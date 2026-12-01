#if !FEATURE_TIMEPROVIDER
#nullable enable

namespace System.Threading;

// https://learn.microsoft.com/dotnet/api/system.threading.itimer
internal interface ITimer : IDisposable
        // Task infrastructure is required for async method support
#if FEATURE_TASK
        , IAsyncDisposable
#endif
{
    bool Change(TimeSpan dueTime, TimeSpan period);
}
#endif
