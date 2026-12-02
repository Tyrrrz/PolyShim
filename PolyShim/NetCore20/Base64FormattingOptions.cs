#nullable enable

namespace System;

// https://learn.microsoft.com/dotnet/api/system.base64formattingoptions
[Flags]
internal enum Base64FormattingOptions
{
    None = 0,
    InsertLineBreaks = 1,
}
