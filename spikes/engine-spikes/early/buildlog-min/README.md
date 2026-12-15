# Spike: one rule end to end from the build log

One rule works end to end in one file of about 140 lines: statement, build log, exact compile, facts and check. On the `Notes` fixture of this repository, the full check takes 5 to 11 s. The build log comes from a build with no compile, so the check does not wait for `csc`.

## Flow

```mermaid
flowchart LR
    R["Rule statement"] --> C["Check"]
    B["dotnet build -bl"] --> L["binlog"]
    L -->|Basic.CompilerLog| P["Compilation"]
    L -->|csc arguments| S[".rsp file"]
    S -->|CSharpCommandLineParser| P
    P --> F["Facts: paths, uses, lines"]
    F --> C
    C --> O["Findings"]
```

## The rule

The statement makes a record. The record holds its data and its logic.

```csharp
var rule = Rule.For<Feature>().Denies<Feature>().InOther<Feature>();
// → DeniesInOther(Subject: Feature, Target: Feature, Group: Feature), with Check(types)
```

## Build log with no compile

The check builds with `-p:SkipCompilerExecution=true -p:ProvideCommandLineArgs=true -p:BuildProjectReferences=false`. MSBuild then gives the `csc` arguments, and `csc` does not run. Buildalyzer, the input of Stryker.NET, uses the same design-time build. The DLLs of the references must exist, so build the project one time before.

## Results on `tests/Fixtures/Notes`

| Read mode | Build | Read and check | Types |
|---|---|---|---|
| Binlog, with generators | 4.2 s | 6.8 s | 33 |
| Binlog, `--nogen` | 4.4 s | 2.3 s | 26 |
| Response file, `--rsp` | 3.1 s | 2.2 s | 26 |

- **Findings.** 0 findings. With one file added in `Notebook` that uses `PingCommand`, 1 finding: `App/Features/Notebook/SpikeViolation.cs(4)`.
- **Full build, for comparison.** A build with `--no-incremental` takes 18 to 34 s, because it also builds the framework projects of this repository. It also runs the current analyzer, which writes `State/` files. The build with no compile does not.
- **Generators.** Most of the read time is the second run of the generators. The 7 generated types are not app types, so `--nogen` is sufficient for a folder rule.
- **Sample** (`../test-shape/sample/App`): 3 findings with lines, also the use of a `const`.

## Unity

Unity is not installed in this container, so the spike does not run in Unity.

- Unity does not use MSBuild to compile, so it has no binlog.
- Unity calls `csc` with a response file. The input `--rsp` reads such a file with `CSharpCommandLineParser`, the parser of `csc`.
- The spike makes the response file from the binlog. In Unity, the check must find the response file that Unity writes for each assembly. The place of this file in a Unity project is not checked here.
- Roslyn targets `netstandard2.0`, so the Unity Editor can load it.

## Run

1. Go to `spikes/engine-spikes/early/buildlog-min/`.
2. Build the project one time: `dotnet build ../test-shape/sample/App/App.csproj`.
3. Run `dotnet run -- ../test-shape/sample/App/App.csproj`.
4. To read the compile before the generators, add `--nogen`. To read it from a response file, add `--rsp`.

## Limits of the spike

- One rule, one project, one target framework.
- A type binds to the folder after `Features/`. There is no part tree.
- No error check of the compile, and no settings.
- The response file input does not run the generators.
