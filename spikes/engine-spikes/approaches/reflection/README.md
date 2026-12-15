# Spike: reflection on the DLL

This approach reads the built DLL of each source project with Mono.Cecil. It is the method of ArchUnitNET and NetArchTest. On the sample app it gives the 5 distinct expected findings, all with line 0, because a DLL without a PDB has no line numbers.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `ReflectionFacts.cs` | Builds each project, then reads the facts |
| `SourceBuild.cs` | The build with the generator, gives the DLL path |
| `TypeSource.targets` | Adds the generator as an `Analyzer` item |
| `AssemblyReader.cs` | Reads each DLL, makes one `TypeFact` per type |
| `TypeSources.cs` | Reads the path of each type from the DLL |
| `BaseReader.cs` | The base types and interfaces, through all levels |
| `UseReader.cs` | The uses in signatures, attributes and method IL |
| `TypeKey.cs` | The metadata full name of a type reference |
| `Generator/TypeSourceGenerator.cs` | The source generator: one line per type |
| `Generator/TypeSource.cs` | The type key and the attribute line |

Size: 10 `*.cs` files with 189 lines, and 3 build files with 35 lines.

## Paths

A DLL has no source path for a type. The spike adds the paths to the DLL with a source generator.

```mermaid
flowchart LR
    F["ReflectionFacts"] -->|starts| B["dotnet build"]
    T["TypeSource.targets"] -->|adds| G["Generator.dll"]
    B -->|imports| T
    G -->|writes| A["AssemblyMetadata attributes"]
    A -->|go into| D["Source DLL"]
    F -->|reads| D
```

```
dotnet build <project> -t:Build -getProperty:TargetPath
    -p:CustomAfterMicrosoftCommonTargets=<output>/TypeSource.targets -p:ArtifactsPath=<output>/check/sources
```

| Property | Reason |
|---|---|
| `CustomAfterMicrosoftCommonTargets` | Native MSBuild hook; no change to the projects |
| `ArtifactsPath` | The build output stays in this spike |
| `-getProperty:TargetPath` | One call gives the build and the path |

The generator writes one line for each declared type:

```csharp
[assembly: global::System.Reflection.AssemblyMetadata("SampleApp.Notes.Note", "/abs/path/Notes/Note.cs")]
```

`AssemblyMetadataAttribute` is a BCL attribute, so the generator adds no new type to the DLL. The fact source makes each path relative to the root of the runner, for example `Notes/Note.cs`. Only a type with a path becomes a `TypeFact`. The build of `Reflection.csproj` copies `Generator.dll` and `TypeSource.targets` next to `umpire.dll`.

## Facts

| Fact | Source in the DLL |
|---|---|
| Key | `FullName`, `/` changed to `+` |
| Name | `Name` without the generic arity |
| Bases | Base type chain and interfaces, with `Resolve()` |
| Uses: signatures | Base, interfaces, fields, properties, events, methods |
| Uses: attributes | Attributes of the type and its members |
| Uses: bodies | IL operands, local variables, catch types |

Each nested type with a name that starts with `<` belongs to its owner. This merges lambdas, async methods and iterators into the type that declares them. Each use has the path of its type and line 0.

## Times on the sample app

| Step | Run 1 | Run 2 |
|---|---|---|
| Build the rules | 3.0 s | 3.4 s |
| Find the sources, load the rules | 2.7 s | 3.9 s |
| Build the 2 projects | 2.8 s | 3.2 s |
| Read the facts | 0.08 s | 0.13 s |
| Check | 0.004 s | 0.004 s |

## Problems and limits

- **No lines.** Each use has line 0. Two uses on different lines give one finding.
- **Full build.** The step makes a full build with restore, copy and output.
- **Compiler code.** The IL also shows compiler members, for example the record members. Roslyn approaches do not see these uses.
- **Partial types.** A partial type gets the path of its first file only.
- **Absolute paths in the DLL.** The DLL of this spike keeps the absolute source paths.
- **The second build.** The build of `Storage` also builds `Notes` again, because of the project reference.
- **No change to the sample app.** After a normal build, the sample DLLs have no path attributes.

## Run

1. Go to `spikes/engine-spikes/approaches/reflection/`.
2. Run `dotnet run -- check ../../base/rules/Rules.csproj`.
