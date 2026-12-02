# Contributing

## Local Development

This project relies on [DevContainers](https://containers.dev) for setting up the local development environment in a consistent and reproducible manner.
Make sure you use VS Code or any other [compatible IDE or tooling](https://containers.dev/supporting) for it to work.

## Authoring Polyfills

### Layout

- `PolyShim/` contains the polyfill source files embedded into `PolyShim.Generators` and shipped in the `PolyShim` package
- Files are organized by the version of .NET (Core) where the original API is provided natively, for example:
  - `PolyShim/NetCore20/`
  - `PolyShim/NetCore30/`
  - `PolyShim/Net50/`
  - `PolyShim/Net60/`
  - `PolyShim/Net90/`
- The file name matches the type which is (or whose members are) being polyfilled (e.g., `String.cs`, `Queue.cs`, `File.cs`, `BitOperations.cs`)
- `PolyShim.Tests/` mirrors this layout with tests like `PolyShim.Tests/Net60/StringTests.cs`

### Implementation patterns

- Type polyfills
  - Types added in newer frameworks are recreated in their corresponding `System.*` namespace
  - Example:
    - Original type: `System.Span`
    - Polyfill source: `PolyShim/NetCore21/Span.cs`
    - Definition: `namespace System;` and `internal readonly ref struct Span<T>`
    - Implementation: recreation of the original
  - Add a documentation link for the original type as a comment above the definition
- Member polyfills
  - Missing members are added as global extension members to existing types
  - These are defined as `internal static class MemberPolyfills_<Framework>_<Type>` and use the `extension(...)` block syntax.
  - Omit the namespace declaration to make the extension members available globally
    - Except when polyfilling other extension members (e.g., `System.Linq.EnumerableExtensions`), in which case keep the original namespace
  - Example:
    - Original type: `System.Collections.Generic.Queue`
    - Polyfill source: `PolyShim/NetCore20/Queue.cs`
    - Definition: `internal static class MemberPolyfills_NetCore20_Queue`
    - Implementation: `extension(Queue<T> queue)` and members such as `TryDequeue()`/`TryPeek()`
  - Add a documentation link for the original member as a comment above each definition
- All type declarations should be internal
- All relevant declarations should be marked with `[ExcludeFromCodeCoverage]`, guarded by the `POLYSHIM_INCLUDE_COVERAGE` compilation constant
- One source file should only contain polyfills related to one type and one framework version
- Use `#if` statements only when the implementation differs by target or requires a specific platform or dependency
  - The generator evaluates these conditions for the consuming compilation and emits only the applicable implementation
  - Keep the scope of the condition as narrow as possible and precede it with a short explanation
- Try to use existing polyfills where implementing others; avoid duplication as much as possible
- Add `#nullable enable` to each source file to ensure nullability checks even if the consumer has them disabled
- Always prioritize correctness over simplicity and simplicity over performance

Typical skeletons:

- Type polyfill:
    ```csharp
    #nullable enable
    #pragma warning disable CS0436

    using System.Diagnostics.CodeAnalysis;

    namespace System.Numerics;

    #if !POLYSHIM_INCLUDE_COVERAGE
    [ExcludeFromCodeCoverage]
    #endif
    internal static class BitOperations
    {
        public static int PopCount(uint value) { /* ... */ }
    }
    ```
- Member polyfill:
    ```csharp
    #nullable enable
    #pragma warning disable CS0436

    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;

    #if !POLYSHIM_INCLUDE_COVERAGE
    [ExcludeFromCodeCoverage]
    #endif
    internal static class MemberPolyfills_NetCore20_Queue
    {
        extension<T>(Queue<T> queue)
        {
            public bool TryDequeue(out T? result) { /* ... */ }
        }
    }
    ```

### Source-generated polyfills

All polyfill sources are embedded in `PolyShim.Generators` and delivered by the source generator in the `PolyShim` package.
The generator evaluates conditional implementations for the consuming compilation, then removes declarations whose API is already available:

- Type declaration: the type's full name (namespace + name + arity)
  - Static classes that polyfill members of an existing type (e.g. `RuntimeHelpers.GetSubArray`) are only removed when all their public members already exist
- Member in an `extension(...)` block: the receiver type plus the member's name, kind, static-ness and parameter types
  - Receivers that can't be resolved by name (e.g. arrays) are always emitted

No per-file source inclusion list is needed. When adding a polyfill, place its source in the corresponding framework directory; API detection determines whether it is emitted.

### Testing

Tests run against the latest version of .NET, as well as the oldest version of .NET that the test framework supports.
The former is used to verify the assertions themselves, while the latter is used to verify the polyfill implementations using those assertions.
