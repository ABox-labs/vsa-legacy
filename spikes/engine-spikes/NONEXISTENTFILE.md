# Research: forcing the compile target with NonExistentFile

The use of `NonExistentFile` in the spikes has a low risk. Microsoft tools set the same global property for the same purpose: the Roslyn `MSBuildWorkspace` and `dotnet watch`. No public document defines the property, so it is a de facto contract, not an official one.

## Context

- **Problem:** an approach that reads the `csc` arguments needs the `CoreCompile` target to run. MSBuild skips that target when the project is up to date.
- **Fix in the spikes:** `-p:NonExistentFile=__umpire__/__always__`. `NonExistentFile` is in the **Outputs** of `CoreCompile`. A missing output makes the target out of date, so it always runs.
- **Source of this document:** a web search and a read of the SDK targets. Each claim has a link.

## What the property is

- `Microsoft.Common.CurrentVersion.targets` sets it in the target `_ComputeNonExistentFileProperty`, only if `BuildingInsideVisualStudio=true`. Its comment says that the purpose is to always run `CoreCompile`. See [referencesource](https://referencesource.microsoft.com/MSBuildProperties/R/NonExistentFile.html).
- `Microsoft.CSharp.Core.targets` puts it in the outputs of `CoreCompile`. See [source.dot.net](https://source.dot.net/MSBuildFiles/C/hostedtoolcache/windows/dotnet/sdk/10.0.300/Roslyn/Microsoft.CSharp.Core.targets.html).
- The [design-time build document](https://github.com/dotnet/project-system/blob/main/docs/design-time-builds.md) and Microsoft Learn do not name it. Its name has no underscore prefix, and it exists since MSBuild 4.

## Tools that set it

| Tool | Sets `NonExistentFile` | Uses the IDE switch |
|---|---|---|
| Roslyn `MSBuildWorkspace` on .NET | Yes, directly | No |
| `dotnet watch` | Yes, directly | No |
| Roslyn project data (C# Dev Kit) | Yes, in its targets | No |
| Buildalyzer | Yes, directly | No |
| OmniSharp | Only through the switch | Yes |

- **Roslyn:** [ProjectBuildManager.cs](https://github.com/dotnet/roslyn/blob/main/src/Workspaces/MSBuild/BuildHost/Build/ProjectBuildManager.cs) also sets `DesignTimeBuild`, `BuildProjectReferences=False`, `BuildingProject=False`, `ProvideCommandLineArgs` and `SkipCompilerExecution`.
- **`dotnet watch`:** [EvaluationResult.cs](https://source.dot.net/Microsoft.DotNet.HotReload.Watch/Build/EvaluationResult.cs.html). Its comment: "force CoreCompile task to execute and return command line args even if all inputs and outputs are up to date".
- **Buildalyzer:** [EnvironmentFactory.cs](https://github.com/phmonte/Buildalyzer/blob/main/src/Buildalyzer/Environment/EnvironmentFactory.cs).
- **OmniSharp:** [ProjectLoader.cs](https://github.com/OmniSharp/omnisharp-roslyn/blob/master/src/OmniSharp.MSBuild/ProjectLoader.cs).

## Discussion on the web

The search found no issue or blog post that reports a break or warns against the property. The only explanations are code comments and an old [MSBuild blog post](https://learn.microsoft.com/en-us/archive/blogs/msbuild/msbuild-in-visual-studio-part-9-compiling-at-design-time-using-the-in-process-compiler).

## Alternatives

| Alternative | Result |
|---|---|
| `--no-incremental` or Rebuild | Deletes the outputs; not read-only |
| `CompileDesignTime` target | Visual Studio only; not in the SDK |
| `-getItem`, `-getTargetResult` | Reads a result; does not force |
| `CustomAdditionalCompileOutputs` | Needs a change to each project |
| `DesignTimeBuild=true` alone | No effect on the up-to-date check |
| `BuildingInsideVisualStudio=true` | Works, but depends on an IDE |

A test on SDK 10.0.116 with an up-to-date `classlib`: `DesignTimeBuild=true` alone returned no arguments. `NonExistentFile` returned 205 arguments, and no file of the project changed.

## Recommended command

```
dotnet build <project> -t:Compile -p:DesignTimeBuild=true -p:SkipCompilerExecution=true
    -p:ProvideCommandLineArgs=true -p:BuildProjectReferences=false
    -p:NonExistentFile=__umpire__/__always__ -getItem:CscCommandLineArgs
```

`DesignTimeBuild=true` is optional. It makes the command match Roslyn and `dotnet watch`.
