# Spike: the MSBuild arguments

This approach gives the 9 expected findings on the sample app, with no binlog and no Basic.CompilerLog. MSBuild gives the exact `csc` arguments of each source project as JSON, and Roslyn parses them with `CSharpCommandLineParser`. The arguments of the 2 projects take 1.4 s, and the compile and the facts take 0.9 s together.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `MsbuildArgsFacts.cs` | Gets the arguments, compiles, then reads the facts |
| `CscArguments.cs` | The design-time build and the read of the JSON |
| `ProjectCompiler.cs` | Parses the arguments and makes the `CSharpCompilation` |

## Compile

```
dotnet msbuild <project> -t:Compile -p:SkipCompilerExecution=true -p:ProvideCommandLineArgs=true
    -p:BuildProjectReferences=false -p:NonExistentFile=__umpire__/__always__ -getItem:CscCommandLineArgs
```

| Property | Reason |
|---|---|
| `SkipCompilerExecution` | MSBuild gives the `csc` arguments; `csc` does not run |
| `ProvideCommandLineArgs` | The `Csc` task writes the `CscCommandLineArgs` items |
| `BuildProjectReferences` | The build of the rules already built the references |
| `NonExistentFile` | An input that does not exist, so the compile target always runs |
| `-getItem` | MSBuild 17.8+ writes the items as JSON to stdout |

Each item is one argument, so the tool does not split a command line. `CSharpCommandLineParser.Default.Parse(arguments, projectDir, null)` gives these parts:

| Part | Use |
|---|---|
| `SourceFiles` | Parsed with `ParseOptions` into syntax trees |
| `MetadataReferences` | `MetadataReference.CreateFromFile`, with the aliases |
| `CompilationOptions` | The options of the `CSharpCompilation` |
| `CompilationName` | The assembly name |

No generators and no analyzers run. The spike uses only `Microsoft.CodeAnalysis.CSharp` 5.13.0, through `../../base/roslyn/`, and `System.Text.Json` of the runtime.

## Times on the sample app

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
- Each project starts one `dotnet msbuild` process of about 0.7 s. `-getItem` takes one project for each call.
- If the restore did not run, MSBuild gives `NETSDK1004` and an empty item list. The runner builds the rules first, so the restore always ran.
- The spike does not read `/analyzerconfig` files. The facts do not need them.
- No workaround was necessary. The first attempt gave the 9 findings.

## Run

1. Go to `spikes/engine-spikes/approaches/msbuild-args/`.
2. Run `dotnet run -- check ../../base/rules/Rules.csproj`.
