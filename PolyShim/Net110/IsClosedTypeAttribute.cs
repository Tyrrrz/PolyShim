#if (NETCOREAPP && !NET11_0_OR_GREATER) || (NETFRAMEWORK) || (NETSTANDARD)
#nullable enable

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

// https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.isclosedtypeattribute
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal class IsClosedTypeAttribute : Attribute
{
    public Type[] DerivedTypes { get; set; } = [];
}
#endif
