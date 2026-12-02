#nullable enable

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

// https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callermembernameattribute
[AttributeUsage(AttributeTargets.Parameter)]
#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal class CallerMemberNameAttribute : Attribute;
