# Spike: rules in a separate project, with real types

A rule names real types (`Rule.For<Handler>().Denies<Repository>()`), and a test checks it against the compile of the project that has these types. The rule finds a use through `var` and a method return, with no type name in the text. The test takes 2.3 s: 1.6 s for the compile, 0.6 s for the check.

## Projects

```mermaid
flowchart LR
    T["Tests"] -->|references| R["Rules"]
    T -->|references| S["Source"]
    R -->|references| S
    T -->|"build -t:Compile, binlog"| C["Compilation of Source"]
    R -->|"Check(compilation)"| C
```

| Project | Contains |
|---|---|
| `Source` | `Handler`, `Repository` and their children |
| `Rules` | `SourceRules.All`, and the rule record `Denies` with its `Check` |
| `Tests` | Gets the compile of `Source`, runs each rule |

## The bridge from a type to a symbol

`Rules` references `Source`, so `typeof(Handler)` is a real type. The check finds the same type in the compile by its full name:

```csharp
var from = compilation.GetTypeByMetadataName(From.FullName!);
```

"`T` or a child of `T`" walks the base types and the interfaces of the symbol.

## The compile of `Source`

The test runs `dotnet build Source.csproj -t:Compile` with these properties:

| Property | Reason |
|---|---|
| `SkipCompilerExecution=true` | MSBuild gives the `csc` arguments, `csc` does not run |
| `ProvideCommandLineArgs=true` | The binlog keeps the `csc` arguments |
| `BuildProjectReferences=false` | The test build already built the references |
| `IntermediateOutputPath=obj/check/` | The compile target is never up to date, so it always runs |

`-t:Compile` stops after the compile target, so no copy step runs. Basic.CompilerLog reads the binlog and gives the `Compilation`.

## Run

1. Go to `spikes/engine-spikes/early/three-projects/`.
2. Run `dotnet test Tests/Tests.csproj`.
