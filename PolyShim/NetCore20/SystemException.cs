#nullable enable

using System.Diagnostics.CodeAnalysis;

namespace System;

// https://learn.microsoft.com/dotnet/api/system.systemexception
#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal class SystemException(string? message = null, Exception? innerException = null)
    : Exception(message, innerException);
