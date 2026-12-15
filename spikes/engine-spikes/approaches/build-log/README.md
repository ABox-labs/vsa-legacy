# Spike: the build log

This approach gets the exact compile of each source project from a binlog of a design-time build, read with Basic.CompilerLog. It is the method of Basic.CompilerLog. On the sample app it gives the 9 expected findings. The compile of the 2 projects takes 2.8 s.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `BuildLogFacts.cs` | Compiles each project, then reads the facts with `../../base/roslyn/` |
| `ProjectCompiler.cs` | The design-time build and the read of the binlog |

## Compile

```
dotnet build <project> -t:Compile -p:SkipCompilerExecution=true -p:ProvideCommandLineArgs=true
    -p:BuildProjectReferences=false -p:NonExistentFile=__umpire__/__always__ -bl:<binlog>
```

| Property | Reason |
|---|---|
| `SkipCompilerExecution` | MSBuild gives the `csc` arguments; `csc` does not run |
| `ProvideCommandLineArgs` | The binlog keeps the `csc` arguments |
| `BuildProjectReferences` | The build of the rules already built the references |
| `NonExistentFile` | A missing output, so the compile target always runs |

`-t:Compile` stops after the compile target, so no copy step runs. Basic.CompilerLog reads the binlog and gives the `Compilation`. No generators run.

## Times on the sample app

| Step | Time |
|---|---|
| Build the rules | 2.0 s |
| Find the sources, load the rules | 2.2 s |
| Compile the 2 projects | 2.8 s |
| Read the facts | 0.7 s |
| Check | 0.01 s |

## Run

1. Go to `spikes/engine-spikes/approaches/build-log/`.
2. Run `dotnet run -- check ../../base/rules/Rules.csproj`.
