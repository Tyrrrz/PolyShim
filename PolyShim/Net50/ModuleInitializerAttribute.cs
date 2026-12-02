#nullable enable

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

// https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.moduleinitializerattribute
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
#if !POLYSHIM_INCLUDE_COVERAGE
[ExcludeFromCodeCoverage]
#endif
internal class ModuleInitializerAttribute : Attribute;
