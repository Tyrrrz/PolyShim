#if (NETCOREAPP && !NETCOREAPP2_0_OR_GREATER) || (NETFRAMEWORK && !NET20_OR_GREATER) || (NETSTANDARD && !NETSTANDARD2_0_OR_GREATER)
#nullable enable

namespace System;

// https://learn.microsoft.com/dotnet/api/system.base64formattingoptions
[Flags]
internal enum Base64FormattingOptions
{
    None = 0,
    InsertLineBreaks = 1,
}
#endif
