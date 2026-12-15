# Spike: the analyzer in the build

On the sample app this approach gives the 9 expected findings as `UMP001` build warnings. A `DiagnosticAnalyzer` checks the rules in the normal compile of each project, which is the method of NsDepCop and of the current Umpire. The analyzer adds 0.1 s to the build of the 2 projects, but the sample app compiles twice and the analyzer must target `net10.0`.

## Files

| File | Job |
|---|---|
| `Umpire.targets` | The MSBuild hook: adds the analyzer items |
| `Analyzer.csproj` | The analyzer, linked to `../../base/roslyn/` sources |
| `ArchitectureAnalyzer.cs` | The entry point: facts, rules, check, diagnostics |
| `UmpireOptions.cs` | Reads the MSBuild properties of the hook |
| `RulesLoader.cs` | Loads the rules assembly, builds the rules |
| `PathGenerator.cs` | Writes the path of each type into the assembly |
| `ReferenceFacts.cs` | Reads the paths of the referenced types |
| `FindingReport.cs` | Changes a finding into a compiler diagnostic |

The project compiles `FactReader.cs`, `UseReader.cs` and `TypeKey.cs` of `../../base/roslyn/` as linked files. It references `../../base/definition/`.

## How it works

```mermaid
flowchart LR
    R["Build rules"] -->|makes| D["Rules.dll, Notes.dll, Storage.dll"]
    D -->|analyzer items| C["Compile Notes, Storage"]
    H["Umpire.targets"] -->|adds| C
    C -->|runs| A["ArchitectureAnalyzer"]
    A -->|reports| W["UMP001 warnings"]
```

1. The build of `../../base/rules/` makes `Rules.dll`. That build also compiles the sample app one time, with no analyzer.
2. `dotnet build` of `Storage.csproj` gets `Umpire.targets` through `CustomAfterMicrosoftCommonTargets`. The global property also applies to `Notes.csproj`.
3. The hook adds the analyzer and all DLLs of the rules output as `Analyzer` items. It gives `UmpireRules` and `UmpireRoot` to the analyzer as `CompilerVisibleProperty` items.
4. In each compile, `PathGenerator` adds one `AssemblyMetadata` attribute for each type: `Umpire.Path:<key>` and the relative path.
5. `ArchitectureAnalyzer` reads the facts of the compile with `FactReader`. It adds the facts of the referenced types from their `AssemblyMetadata` attributes.
6. The analyzer loads `Rules` with `Assembly.Load`, runs `Checker`, and reports each finding on its line.

The output of the analyzed build goes to `artifacts/sample/`, through the global property `ArtifactsPath`.

## Times on the sample app

| Step | Time |
|---|---|
| Build the rules (prerequisite) | 4.7 s |
| Build the analyzer (one time) | 3.0 s |
| Sample build, warm server, no analyzer | 1.5 s |
| Sample build, warm server, analyzer | 1.6 s |
| Sample build, cold server, no analyzer | 4.4 s |
| Sample build, cold server, analyzer | 4.6 s |
| Sample build, no server, no analyzer | 6.2 s |
| Sample build, no server, analyzer | 6.4 s |

`ReportAnalyzer` gives 0.02 s for the analyzer and 0.01 s for the generator in each project. All sample builds use `--no-incremental`.

## Size

8 files in the folder: 6 `*.cs` files with 114 lines, 1 project file and 1 targets file. The analyzer also compiles 3 files of `../../base/roslyn/` with 78 lines.

## Problems and limits

### Problem 1: the rules project references the sample app

The analyzer loads the rules from an earlier build. This works, with these costs:

- The sample app compiles twice: one time for `Rules.dll`, one time with the analyzer.
- The analyzer loads stale copies of `Notes.dll` and `Storage.dll`, because the rules use `typeof(Note)`.
- If a rule names a new type, first build the rules, then build the sample app again.
- An incremental build skips `CoreCompile`, so it gives no warnings. Use `--no-incremental`.

The compiler server `VBCSCompiler` keeps the analyzer assemblies in memory:

| Change | Result with a running server |
|---|---|
| New `Rules.dll` at the same path | The server loads the new rules |
| `Rules.dll` from a different folder | The server keeps the first `Rules` |
| `dotnet build-server shutdown` | The next build loads all again |

A Linux file system does not lock the DLLs. This spike did not test the locks on Windows.

Other options:

- **Rules name types by string.** This breaks the cycle, because the rules project then has no reference to the sample app. It breaks guideline 6: an IDE rename does not change the rules.
- **Compile the rules in the analyzer.** The compile of `Notes` cannot see `Storage`, so the rules do not compile there.

### Problem 2: the path of a type in another project

`PathGenerator` writes the path of each type into the assembly of its project. It uses the framework attribute `System.Reflection.AssemblyMetadataAttribute`. The reference assembly keeps assembly attributes, so the compile of `Storage` reads the path of `Note` from `obj/Notes/debug/ref/Notes.dll`. No file goes between processes.

Limits:

- The generator changes the output DLL of each project of the app.
- A referenced type has a path and bases, but no uses. Thus "Depends on" across projects does not work.
- A compile sees only its own project and its references. Thus a "Count" check across all projects does not work.
- A DLL that the hook did not build has no paths. Its types match no concept that uses `Folder`.

### Problem 3: target framework and Roslyn version

| Item | Result |
|---|---|
| `Microsoft.CodeAnalysis.CSharp` 5.0.0 | Loads; SDK compiler is `5.0.0-2.26569.110` |
| `Microsoft.CodeAnalysis.CSharp` 5.13.0 | `CS9057`: analyzer does not load |
| Analyzer target `net10.0` | Loads in the `dotnet` CLI compiler |
| Analyzer target `netstandard2.0` | Cannot reference `net10.0` definition |

The analyzer targets `net10.0`, because `definition/`, `rules/` and the sample app target `net10.0`. The analyzer build gives the warning `RS1041` for this. The compiler of `dotnet build` runs on .NET 10, so it loads the analyzer. A compiler on .NET Framework, for example the compiler inside Visual Studio, cannot load it.

A test compile of `definition/` and `roslyn/` for `netstandard2.0` needs these changes:

- `LangVersion` `latest` and an `IsExternalInit` polyfill for the records.
- A replacement for `Dictionary.GetValueOrDefault` in `Bindings.cs` (2 calls).
- A replacement for `Path.GetRelativePath` in `FactReader.cs`.

These changes do not help on .NET Framework. `Rules.dll` and the sample DLLs target `net10.0`, and the analyzer must load them for `typeof(Note)`.

## Run

1. Go to `spikes/engine-spikes/`.
2. Run `dotnet build base/rules/Rules.csproj`.
3. Run `dotnet build approaches/analyzer/Analyzer.csproj`.
4. Run this command:

```
dotnet build base/sample-app/Storage/Storage.csproj --no-incremental
    -p:CustomAfterMicrosoftCommonTargets=$PWD/approaches/analyzer/Umpire.targets
    -p:ArtifactsPath=$PWD/artifacts/approaches/analyzer/sample
```

5. Read the `UMP001` warnings.
6. If you change the rules folder, run `dotnet build-server shutdown`.
