#nullable enable

namespace System.Runtime.InteropServices;

// https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.stringmarshalling
internal enum StringMarshalling
{
    Custom = 0,
    Utf8,
    Utf16,
}
