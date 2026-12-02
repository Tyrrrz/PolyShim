#nullable enable

namespace System.Diagnostics.CodeAnalysis;

// https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.doesnotreturnattribute
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal class DoesNotReturnAttribute : Attribute;
