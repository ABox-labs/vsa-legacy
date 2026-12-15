# Spike: the workspace

This approach opens each source project with the Roslyn `MSBuildWorkspace` and gets the `Compilation` from it. On the sample app it gives the 9 expected findings. The compile of the 2 projects takes 4.0 s to 4.8 s.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `WorkspaceFacts.cs` | Compiles the projects, then reads the facts with `../../base/roslyn/` |
| `ProjectCompiler.cs` | Opens the projects in one `MSBuildWorkspace`, gives each compile |

## Compile

```csharp
using var workspace = MSBuildWorkspace.Create();
foreach (var project in projects) await workspace.OpenProjectAsync(project);
workspace.CurrentSolution.Projects.Where(p => paths.Contains(p.FilePath!))   // then GetCompilationAsync()
```

| Package | Version |
|---|---|
| `Microsoft.CodeAnalysis.Workspaces.MSBuild` | 5.13.0 |
| `Microsoft.CodeAnalysis.CSharp.Workspaces` | 5.13.0 |

- **One project, one compile.** `Storage` references `Notes`, so the workspace loads `Notes` with `Storage`. The solution keeps one project for each path. The spike takes each source project from the solution one time, so each type is in the facts one time.
- **No `Microsoft.Build.Locator`.** The workspace runs MSBuild in a separate BuildHost process. The BuildHost finds MSBuild with its own copy of the locator. Our process loads no MSBuild assembly.
- **Generators run.** The workspace runs the source generators of the project in our process. The compile contains their output, for example `RegexGenerator.g.cs`.

### Global properties of the BuildHost

Roslyn sets these properties, not our code. A probe target in a test project wrote their values.

| Property | Value |
|---|---|
| `DesignTimeBuild` | `true` |
| `ProvideCommandLineArgs` | `true` |
| `SkipCompilerExecution` | `true` |
| `NonExistentFile` | `__NonExistentSubDir__/__NonExistentFile__` |
| `BuildProjectReferences` | `false` |
| `BuildingProject` | `false` |
| `ContinueOnError` | `ErrorAndContinue` |
| `ShouldUnsetParentConfigurationAndPlatform` | `false` |
| `BuildingInsideVisualStudio` | Not set |

Version 5.13.0 does not set `BuildingInsideVisualStudio`. The BuildHost DLL contains the name, but the probe target got no value.

## Times on the sample app

| Step | Run 1 (ms) | Run 2 (ms) |
|---|---|---|
| Build the rules | 2853 | 2354 |
| Find the sources, load the rules | 2547 | 2768 |
| Compile the 2 projects | 3950 | 4794 |
| Read the facts | 291 | 290 |
| Check | 6 | 4 |

The compile includes the start of the BuildHost and the evaluation of each project.

## Problems and limits

- **Loop on the main repository.** On `src/libraries/Types/Umpire.Types.csproj` the load did not stop in 280 s. The workspace gave 6216 failures with this text: "Found project with the same file path and output path as another project", always for `Engine.Analyzer.csproj`.
- **Cause.** Each project of the repository references `Engine.Analyzer.csproj` with `AdditionalProperties="UmpireAnalyzerBuild=true"` (`packages/SourceMode/Umpire.EngineAnalyzer.targets`). The workspace does not apply this metadata. Thus the analyzer project and its references get the analyzer reference again, and the load does not stop.
- **Workaround.** `MSBuildWorkspace.Create` with the global property `UmpireNoAnalyzer=true` removes the reference. Then `Umpire.Types` loads in 2 s and `Umpire.csproj` in 3 s.
- **Generator cost.** The compile always contains generator output. The guidelines do not need it, and it costs read time on large apps.
- **Errors are events.** Load errors come through `RegisterWorkspaceFailedHandler`. The spike writes them to the error output.

## Run

1. Go to `spikes/engine-spikes/approaches/workspace/`.
2. Run `timeout 300 dotnet run -- check ../../base/rules/Rules.csproj`.
