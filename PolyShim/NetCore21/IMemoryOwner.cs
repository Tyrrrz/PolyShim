#if !FEATURE_MEMORY
#nullable enable

namespace System.Buffers;

// https://learn.microsoft.com/dotnet/api/system.buffers.imemoryowner-1
internal interface IMemoryOwner<T> : IDisposable
{
    Memory<T> Memory { get; }
}
#endif
