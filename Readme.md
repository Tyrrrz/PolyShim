# PolyShim

[![Status](https://img.shields.io/badge/status-active-47c219.svg)](https://github.com/Tyrrrz/.github/blob/prime/docs/project-status.md)
[![Build](https://img.shields.io/github/actions/workflow/status/Tyrrrz/PolyShim/main.yml?branch=prime)](https://github.com/Tyrrrz/PolyShim/actions)
[![Coverage](https://img.shields.io/codecov/c/github/Tyrrrz/PolyShim/prime)](https://codecov.io/gh/Tyrrrz/PolyShim)
[![Version](https://img.shields.io/nuget/v/PolyShim.svg)](https://nuget.org/packages/PolyShim)
[![Downloads](https://img.shields.io/nuget/dt/PolyShim.svg)](https://nuget.org/packages/PolyShim)
[![Discord](https://img.shields.io/discord/869237470565392384?label=discord)](https://discord.gg/2SUWKFnHSm)

<table>
    <tr>
        <td width="99999" align="center">Development of this project is entirely funded by the community. <b><a href="https://tyrrrz.me/donate">Consider donating to support!</a></b></td>
    </tr>
</table>

<p align="center">
    <img src="favicon.png" alt="Icon" />
</p>

> **Made in 🇺🇦 Ukraine — [despite Russia's best efforts](https://tyrrrz.me/ukraine)**.
> Using this project or its source code comes with the implicit agreement that you condemn Russia's war of aggression against Ukraine, recognize Russia as a terrorist state, and support Ukraine's territorial integrity.

**PolyShim** is a collection of polyfills that enable many modern framework APIs and compiler features for projects targeting older versions of .NET.
Its source generator detects the APIs available to your project and emits only the missing polyfills.

## Install

- 📦 [NuGet](https://nuget.org/packages/PolyShim): `dotnet add package PolyShim`

> [!IMPORTANT]
> In order to make use of this package, your project needs to be built with the latest major version of the .NET SDK.
> Note that this is unrelated to the target framework of your project, which can be set to any supported version.

## Features

- Facilitates compiler support for:
  - [Union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union)
  - [Closed types](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/closed)
  - [Nullable reference types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/nullable-reference-types)
  - [Record types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record)
  - [Init-only properties](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/init)
  - [Required properties](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/required)
  - [Value tuples](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-tuples)
  - [Index and range operators](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/ranges)
  - [Caller information](https://learn.microsoft.com/dotnet/csharp/language-reference/attributes/caller-information)
  - Module initializers
  - Overload priority
- Provides type polyfills for:
  - `ValueTuple<...>`
  - `Index` and `Range`
  - `Span<T>` and `Memory<T>`
  - `DateOnly` and `TimeOnly`
  - `Lock`
  - `HashCode`
  - `ArrayPool<T>`
  - `ValueTask` and `ValueTask<T>`
  - `TaskCompletionSource`, `IValueTaskSource<T>`
  - `IAsyncEnumerable<T>` and `IAsyncDisposable`
  - [...and 150+ more](Signatures.md)
- Provides member polyfills for:
  - `string.Create(...)`, `string.ReplaceLineEndings(...)`, etc.
  - `Stream.ReadExactly(...)`, `Stream.ReadAtLeast(...)`, etc.
  - `IEnumerable<T>.Chunk(...)`, `IAsyncEnumerable<T>.TakeLast(...)`, etc.
  - `Task.WaitAsync(...)`, `Task.WhenEach(...)`, etc.
  - `Parallel.ForEachAsync(...)`, `Parallel.ForAsync(...)`, etc.
  - `File.WriteAllTextAsync(...)`, `File.ReadAllTextAsync(...)`, etc.
  - `Environment.ProcessPath`, `Environment.ProcessId`, etc.
  - `OperatingSystem.IsWindows()`, `OperatingSystem.IsLinux()`, etc.
  - [...and 700+ more](Signatures.md)
- Adjusts polyfills based on available capabilities
- Targets .NET Standard 1.0+, .NET Core 1.0+, .NET Framework 3.5+
- Imposes no run-time dependencies

## Usage

**PolyShim** polyfills come in two forms:

- **Type polyfills**, which define missing built-in types by reimplementing them from scratch.
- **Member polyfills**, which are provided through global extension members that substitute missing members on existing built-in types.

During compilation, the source generator checks the APIs available to your project and adds missing polyfills as internal source.
You can then use them in your code by referencing the corresponding types or members as if they were defined natively.

> [!NOTE]
> Polyfills are only applied to types and members that are not already provided by the target framework or referenced assemblies.

### Type polyfills

**PolyShim** provides various types that are not available natively on older target frameworks.
These types are defined within the corresponding `System.*` namespaces and mimic the behavior of their original implementations as closely as possible.

For example, with **PolyShim** you can use the `Index` and `Range` structs (added in .NET Core 3.0) on any version of .NET:

```csharp
using System;

// On newer frameworks, this references the framework-provided types.
// On older frameworks, this references the polyfilled types.
// Same code works everywhere without any changes.
var index = new Index(1, fromEnd: true);
var range = new Range(
    new Index(3),
    new Index(1, true)
);
```

You can also use compiler features that rely on these types, such as the advanced indexing and slicing operators:

```csharp
var array = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// On newer frameworks, these operators rely on the framework-provided types.
// On older frameworks, these operators rely on the polyfilled types.
// Same code works everywhere without any changes.
var last = array[^1];
var part = array[3..^1];
```

> [!NOTE]
> **PolyShim** automatically sets your project's language version to latest, so that you can use all modern compiler features without any additional configuration.

> [!NOTE]
> You can find the full list of type polyfills [here](Signatures.md).

### Member polyfills

**PolyShim** provides a number of extension members that act as shims for instance or static members that are not available natively on older target frameworks.
These extension members are defined within the global namespace, so they can be used on the corresponding types just like intrinsic members, without any additional `using` directives.

For example, with **PolyShim** you can reference the `Environment.ProcessId` static property (added in .NET 5.0) on any version of .NET:

```csharp
using System;

// On newer frameworks, this references the framework-provided property.
// On older frameworks, this references the polyfilled (extension) property.
// Same code works everywhere without any changes.
var processId = Environment.ProcessId;
```

> [!NOTE]
> You can find the full list of member polyfills [here](Signatures.md).

### Unsafe code

Certain polyfills that implement low-level memory manipulation features (e.g., `Span<T>.ctor(void*, int)`) require unsafe code to work.
Because **PolyShim** is a source-only package, unsafe code needs to be enabled in your project if you wish to use those polyfills.
To do that, set the `<AllowUnsafeBlocks>` property to `true`:

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>

    <!-- Enable unsafe code for polyfills that require it -->
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="PolyShim" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

For example, with unsafe code enabled, you can use stack-allocated span initialization on any version of .NET:

```csharp
Span<byte> buffer = stackalloc byte[256];
```
