# Spike: the MSBuild arguments

This approach gives the 9 expected findings on the sample app, with no binlog and no Basic.CompilerLog. MSBuild gives the exact `csc` arguments of each source project as JSON, and Roslyn parses them with `CSharpCommandLineParser`. The arguments of the 2 projects take 1.4 s, and the compile and the facts take 0.9 s together.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `MsbuildArgsFacts.cs` | Gets the arguments, compiles, then reads the facts |
| `CscArguments.cs` | Starts the one MSBuild call and reads the JSON |
| `ProjectCompiler.cs` | Parses the arguments and makes the `CSharpCompilation` |
| `msbuild/UmpireArgs.proj` | The entry of the MSBuild call: calls each source project in parallel |
| `msbuild/UmpireArgs.targets` | Added to each source project: returns its `csc` arguments |

## Compile

One MSBuild process gives the `csc` arguments of all source projects:

```
dotnet msbuild msbuild/UmpireArgs.proj -t:UmpireArgs -m -p:UmpireProjects=<project>|<project> -getItem:UmpireArg
```

`UmpireArgs.proj` calls the target `UmpireCscArgs` of each project with the `MSBuild` task, with `BuildInParallel`. It gives these global properties to each project:

| Property | Reason |
|---|---|
| `SkipCompilerExecution` | MSBuild gives the `csc` arguments; `csc` does not run |
| `ProvideCommandLineArgs` | The `Csc` task writes the `CscCommandLineArgs` items |
| `BuildProjectReferences` | The build of the rules already built the references |
| `NonExistentFile` | An input that does not exist, so the compile target always runs |
| `CustomAfterMicrosoftCommonTargets` | Adds `UmpireArgs.targets` to the project, with no change to the project |

The target `UmpireCscArgs` runs `Compile`, then returns each argument with the metadata `Project`. The tool groups the arguments by `Project`. `-getItem` needs MSBuild 17.8 or newer, and it does not accept a solution file (`MSB1063`).

Each item is one argument, so the tool does not split a command line. `CSharpCommandLineParser.Default.Parse(arguments, projectDir, null)` gives these parts:

| Part | Use |
|---|---|
| `SourceFiles` | Parsed with `ParseOptions` into syntax trees |
| `MetadataReferences` | `MetadataReference.CreateFromFile`, with the aliases |
| `CompilationOptions` | The options of the `CSharpCompilation` |
| `CompilationName` | The assembly name |

No generators and no analyzers run. The spike uses only `Microsoft.CodeAnalysis.CSharp` 5.13.0, through `../../base/roslyn/`, and `System.Text.Json` of the runtime.

## Config mode

`check` with no rules project starts the config mode (`ConfigCheck.cs`). The sample is `../../base/config-app/`.

1. The tool finds the nearest `.umpireconfig` at or above the current folder. Its folder is the root.
2. It reads the key `umpire.architecture`, for example `"Sample.Pack.SamplePack, Sample.Pack"`.
3. It finds each `*.csproj` below the root. It skips `bin/`, `obj/` and the folders whose names end with `~`.
4. One MSBuild call restores and builds these projects, then returns their `csc` arguments and their `ReferencePath` items.
5. The tool finds the pack assembly in the `ReferencePath` items of the app, loads it and makes the architecture.
6. The facts and the check are the same as in the rules mode.

| Case | Result |
|---|---|
| Run from the root or from `Storage/` | 5 findings, the expected result |
| No `.umpireconfig` | `No .umpireconfig at or above <folder>` |
| No project references the pack | `No project of the app references Sample.Pack` |
| Time, warm | 4.3 s: 2.8 s for the build and the arguments, 1.5 s for the facts |

Limits of the spike:

- A regular expression reads the key. The real tool uses the TOML reader of `.umpireconfig`.
- The tool does not skip test projects. `IsTestProject` from the same MSBuild call can do it.
- `ReferencePath` gives the implementation DLL of a project reference. For a package, it gives the compile asset. This is the implementation only if the package has no `ref/` folder.
- The tool loads the pack in its own load context, with its own copy of the definition API. A pack of another version of the API is not tested.

## Times with one MSBuild call

The times are the mean of three runs, from the end of the load to the end of the check.

| Case | build-log | msbuild-args, one call for each project | msbuild-args, one call |
|---|---|---|---|
| 1 × 1 | 3.5 s | 2.0 s | 2.2 s |
| 20 × 1 | 5.7 s | 12.0 s | 3.3 s |

The expectation check (`../../base/expect/verify.sh`) gives 13 of 14 cases, the same as before. Generated code is the one miss.

## Times on the sample app, one call for each project

| Step | Run 1 | Run 2 |
|---|---|---|
| Build the rules | 1.9 s | 1.6 s |
| Find the sources, load the rules | 2.1 s | 2.1 s |
| Get the arguments of 2 projects | 1.4 s | 1.5 s |
| Make the compilations | 0.15 s | 0.19 s |
| Read the facts | 0.67 s | 0.79 s |
| Check | 0.004 s | 0.005 s |

Run 1 had up-to-date projects from an earlier run. The first run of the spike took 2.5 s, 2.5 s, 1.6 s, 0.17 s, 0.81 s and 0.004 s.

## Problems and limits

- `CSharpCompilation.Create` binds nothing. Thus the step "compile" is short, and the step "facts" has the bind time.
- The first version started one `dotnet msbuild` process for each project, because `-getItem` takes one project for each call. Each process took about 0.7 s, and 21 projects took 12.0 s. The one call removes this cost.
- The compilations share one `MetadataReference` for each reference file, in one run. Without this, each project loads its own copy of each DLL, and the step "facts" takes 3.8 s for 21 projects, not 1.2 s.
- If a source project sets `CustomAfterMicrosoftCommonTargets`, the global property of the tool replaces it.
- If the restore did not run, MSBuild gives `NETSDK1004` and an empty item list. The runner builds the rules first, so the restore always ran.
- The spike does not read `/analyzerconfig` files. The facts do not need them.
- No workaround was necessary. The first attempt gave the 9 findings.

## Run

1. Go to `spikes/engine-spikes/approaches/msbuild-args/`.
2. Run `dotnet run -- check ../../base/rules/Rules.csproj`.
