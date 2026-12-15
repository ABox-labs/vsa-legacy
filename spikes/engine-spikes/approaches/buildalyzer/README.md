# Spike: Buildalyzer

This approach gives the 9 expected findings on the sample app. It gets the compile inputs of each source project from a Buildalyzer design-time build, as Stryker.NET does. The design-time build of the 2 projects takes 2.1 s to 2.4 s.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `BuildalyzerFacts.cs` | Analyzes, compiles, then reads the facts with `../../base/roslyn/` |
| `ProjectAnalysis.cs` | The Buildalyzer design-time build of one project |
| `ProjectCompiler.cs` | The `CSharpCompilation` from one `IAnalyzerResult` |

## Compile

Buildalyzer 9.0.0 starts one `dotnet msbuild` process for each project. Its logger sends the `Csc` task events back through a pipe. `IAnalyzerResult` gives the source files, the references, the preprocessor symbols and the MSBuild properties.

```csharp
var options = new EnvironmentOptions { Restore = false };
options.TargetsToBuild.Clear();
options.TargetsToBuild.Add("Compile");
options.GlobalProperties["NonExistentFile"] = "__umpire__/__always__";
```

| Option | Reason |
|---|---|
| `Restore = false` | The build of the rules did the restore |
| `TargetsToBuild = Compile` | The default `Clean;Build` deletes the build output |
| `NonExistentFile` | The compile target always runs |

Buildalyzer always sets these global properties for a design-time build:

| Property | Value |
|---|---|
| `DesignTimeBuild` | `true` |
| `SkipCompilerExecution` | `true` |
| `ProvideCommandLineArgs` | `true` |
| `BuildingProject` | `false` |
| `BuildProjectReferences` | `false` |
| `DisableRarCache` | `true` |
| `AutoGenerateBindingRedirects` | `false` |
| `CopyBuildOutputToOutputDirectory` | `false` |
| `CopyOutputSymbolsToOutputDirectory` | `false` |
| `CopyDocumentationFileToOutputDirectory` | `false` |
| `ComputeNETCoreBuildOutputFiles` | `false` |
| `SkipCopyBuildProduct` | `true` |
| `AddModules` | `false` |
| `UseCommonOutputDirectory` | `true` |
| `GeneratePackageOnBuild` | `false` |
| `GenerateResourceMSBuildArchitecture` | `CurrentArchitecture` |
| `SolutionDir` | The folder of the project |

Buildalyzer does not set `BuildingInsideVisualStudio`. It adds `NonExistentFile` only if the targets include `Clean`. It also adds `-noAutoResponse` and `-restore` if `Restore` is true.

`ProjectCompiler` follows `CsharpProjectComponentsBuilder` of Stryker.NET:

1. Parse each source file with `CSharpParseOptions`: `LangVersion` and the preprocessor symbols.
2. Make a metadata reference from each reference path.
3. Make `CSharpCompilationOptions` from the `Nullable` property.
4. Call `CSharpCompilation.Create` with the `AssemblyName` property.

The Buildalyzer.Workspaces path (`GetWorkspace()`) is also possible, but it adds the Workspaces packages and an `AdhocWorkspace`. The Stryker path needs only `Microsoft.CodeAnalysis.CSharp`. Each compile has 0 errors. No generators run.

## Times on the sample app

| Step | Run 1 | Run 2 |
|---|---|---|
| Build the rules | 3.1 s | 2.2 s |
| Find the sources, load the rules | 3.0 s | 3.7 s |
| Design-time build of 2 projects | 2.4 s | 2.1 s |
| Make the 2 compiles | 0.12 s | 0.12 s |
| Read the facts | 0.78 s | 0.91 s |
| Check | 0.01 s | 0.01 s |

The spike has 4 `*.cs` files with 63 lines.

## Problems and limits

- **The default targets delete the build output.** `Clean;Build` deleted `Notes.dll` and `ref/Notes.dll` of the sample app. Thus the compile of `Storage` failed: a reference file did not exist.
- **An up-to-date project gives no compile.** With `Compile` only, MSBuild skips `CoreCompile`, and `Csc` sends no arguments. The result then has no source files and 0 findings. `NonExistentFile` fixes this.
- **The compile options are not exact.** The Stryker path reads some properties, not the `csc` arguments. Other options keep their Roslyn defaults, for example warnings and `AllowUnsafeBlocks`.
- **Two Roslyn versions.** Buildalyzer pulls in Roslyn 4.0.0 for C# and Visual Basic. The project pins both to 5.13.0.
- **Package warnings.** `Microsoft.Build` 17.14.28 pulls in packages with known vulnerabilities (NU1902, NU1903).
- **One process for each project.** The design-time builds run one after the other.

With the `Compile` target, the design-time build does not change the build output of the sample app.

## Run

1. Go to `spikes/engine-spikes/approaches/buildalyzer/`.
2. Run `timeout 300 dotnet run -- check ../../base/rules/Rules.csproj`.
