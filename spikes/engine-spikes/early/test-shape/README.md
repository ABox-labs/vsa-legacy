# Spike: the architecture check as a test

The architecture check can run as one NUnit test, with no analyzer, no `State/` files, no JSON, no PDB and no binding by namespace. The best fact source is the source compile, with its inputs from the build log of the real build: exact files, references and generators, and 0 errors on this repository. Rules that combine ("the last match wins") still need one shared evaluator.

## Context

- **Problem:** the current check uses four forms: statement, compiled model, JSON data and evaluator. Two processes share the JSON files.
- **Question:** can the rule statements carry the rule logic, as in ArchUnitNET and NetArchTest?
- **Purpose:** show the shape with the least code, and find what does not fit.
- **Output:** a running sample, and the fit of each planned feature in `FIT.md`.

## Flow

All steps run in the test process.

```mermaid
flowchart LR
    D["Define"] --> B["Bind"]
    S["Fact source"] -->|TypeFacts| B
    B --> C["Check: rule records"]
    C --> F["Findings"]
```

| Step | Code |
|---|---|
| Define | `Definition`: `Define` builds the part tree, `Rules` builds the rule records |
| Fact source | `IFactSource`: one `TypeFacts` for each type, with paths, traits and uses |
| Bind | `Architecture.Bind`: matches each path to the part tree |
| Check | `IRule.Check` of each rule record |

## Fact sources

The rules and the bind read only `TypeFacts`, so the two sources are interchangeable.

| Item | Reflection | Source |
|---|---|---|
| Parts | Generator, IL reader, reflection | `SourceFacts` |
| Lines of code | 220 | 112 |
| Change to the app build | Generator in each project | None |
| Line of a finding | No | Yes |
| `const` use | No: the IL has the value | Yes |
| Sample time, warm | 1 ms | 130 ms |
| Compile error | Not possible | The check stops |

- **Reflection** (`ReflectionFacts`): the generator `TypeSourceGenerator` writes `[assembly: TypeSource("Sample.Note", "Features/Notes/Domain/Note.cs")]` for each type declaration. `TypeReader` reads signatures, attributes and the IL of method bodies.
- **Source** (`SourceFacts`): one `CSharpCompilation` of the `.cs` files under a root folder, with no MSBuild. The references are the assemblies of the test process (`TRUSTED_PLATFORM_ASSEMBLIES`). Each name in a type declaration gives one use, with its line.
- **Guard of the source:** if the compile has errors, for example `CS0246` (type not found), the check stops and lists them. Thus a difference from the real build is never silent.
- **Global usings:** the caller gives them, for example the list of `ImplicitUsings`.

### Inputs of the source compile

One walker (`CompilationFacts`) reads any Roslyn `Compilation`. Three inputs give the compiles:

| Input | Used by | Inputs come from |
|---|---|---|
| Folder scan (`SourceFacts`) | CodeQL `build-mode: none` | Our guess |
| Build log (`BuildLogFacts`) | Basic.CompilerLog, Stryker.NET | The real `csc` calls |
| Workspace (`WorkspaceFacts`) | `dotnet format`, Roslynator | MSBuild evaluation |

All three give the same findings on the sample. The build log and the workspace need no list of global usings.

### Inputs on this repository

| Input | Project | Result |
|---|---|---|
| Folder scan | `src/` | 8.8 s; 370 errors: no package references |
| Build log | `Umpire.Cli` and its 16 projects | 29 s; 0 errors; 1,095 types |
| Workspace | `Umpire.Cli`, `Umpire.Tags` | Waits until the time limit |

- **Build log, time:** 1.6 s to read the log, 10.6 s to run the generators again, 17.5 s for the walk and the error check. The build with `--no-incremental` adds 32 s.
- **Build log, generators:** the types of `[GeneratedRegex]` are in the compile, with the path `System.Text.RegularExpressions.Generator/...`.
- **Build log, source packages:** the files of the source-only package `Polyfill` are in the compile. Their paths are under `~/.nuget`, so they bind to no part.
- **Build log, two compiles of a project:** the log has the normal build and the analyzer build of each project. The walker keeps the first compile of each assembly.
- **Workspace:** it waits on each project of this repository, also `Umpire.Tags`, which has no project reference. A design-time build of the same project with `dotnet msbuild` takes 1.8 s. The likely cause is a customization in the build files of this repository. This is not proved.
- **Roslyn version:** Roslyn 5.0.0 crashed on the code of this repository. The spike uses 5.13.0. The Roslyn package must be at least as new as the compiler of the SDK.

## Rules

A rule is a record. Its parameters are data, and the record owns its check.

```csharp
rules.For<Feature>().Denies<Feature>().InOther<Feature>();   // UseRule(Feature, Feature, InOther(Feature), Allow: false)
rules.For<Feature>().Uses<Domain>().InOther<Feature>();      // the last match wins: this permits Domain
rules.For<Slice>().Denies<Slice>().InOther<Slice>();
rules.For<Domain>().Must(t => t.Type.IsSealed, "be sealed"); // a predicate, with a required description
```

| Rule kind | Check |
|---|---|
| `MustRule` | Owns its check, one type at a time |
| `UseRule` | Data only. `UsePolicy` selects the last match |

## Sample app

All files of `sample/App/` use the namespace `Sample`. Thus the binding can come only from the folders.

| Type | Part | Finding |
|---|---|---|
| `ListNotesHandler` | `Features/{Feature}/Slices/{Slice}` | Uses another slice, in a method body |
| `PayHandler` | `Features/{Feature}/Slices/{Slice}` | Uses another slice, in an `async` lambda |
| `PayHandler` | `Features/{Feature}/Slices/{Slice}` | None for `Note`: the second rule permits it |
| `PayLimits` | `Features/{Feature}/Slices/{Slice}` | Uses a `const` of another slice: source only |
| `Invoice` | `Features/{Feature}/Domain` | Not sealed |

`PayHandler` is a partial type in two files. The generator writes one attribute for each file.

## Run

1. Go to `spikes/engine-spikes/early/test-shape/`.
2. Run `dotnet test sample/Tests/Tests.csproj`.

The spike has its own `Directory.Build.props`, `Directory.Packages.props`, `global.json` and `.editorconfig`. Thus no build setting of the repository applies.

## Limits of the spike

- `Arch` targets `net10.0`, not `netstandard2.0`. Unity is not tested.
- The bind uses the first file of a partial type.
- The source reads one root folder as one compile. A block with two projects that define the same type name does not compile.
- The spike has no `External` parts, no helpers that follow their user and no folder aliases.
- `FIT.md` lists the planned features that the spike does not cover.
