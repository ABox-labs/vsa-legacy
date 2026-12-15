# Spike: one rule end to end from the build log

One rule works end to end in one file of 134 lines: statement, real build, exact compile, facts and check. On the `Notes` fixture of this repository, the read, the facts and the check take 1.7 s to 7.3 s after the build. A response file (`.rsp`), the input that Unity can give, gives the same findings with no MSBuild.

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

## Results

| Project | Input | Read and check |
|---|---|---|
| Sample (`../test-shape/sample/App`) | Binlog | 3.4 s |
| Sample | Response file | 1.2 s |
| `tests/Fixtures/Notes` | Binlog | 7.3 s |
| `tests/Fixtures/Notes` | Response file | 1.7 s |

- **Build time.** The build with `--no-incremental` takes 2 s for the sample and 18 s to 34 s for `Notes`, which also builds the framework projects of this repository.
- **Read time of the binlog.** Most of it is the load of the analyzers and the second run of the generators.
- **Findings, sample.** 3 findings with lines, also the use of a `const`.
- **Findings, `Notes`.** 0 findings. With one file added in `Notebook` that uses `PingCommand`, 1 finding: `App/Features/Notebook/SpikeViolation.cs(4)`.
- **Response file.** The same findings, but fewer types: it does not run the generators.

## Unity

Unity is not installed in this container, so the spike does not run in Unity.

- Unity does not use MSBuild to compile, so it has no binlog.
- Unity calls `csc` with a response file. The input `--rsp` reads such a file with `CSharpCommandLineParser`, the parser of `csc`.
- The spike makes the response file from the binlog. In Unity, the check must find the response file that Unity writes for each assembly. The place of this file in a Unity project is not checked here.
- Roslyn targets `netstandard2.0`, so the Unity Editor can load it.

## Run

1. Go to `spikes/buildlog-min/`.
2. Run `dotnet run -- ../test-shape/sample/App/App.csproj`.
3. To read the compile from a response file, add `--rsp`.

## Limits of the spike

- One rule, one project, one target framework.
- A type binds to the folder after `Features/`. There is no part tree.
- No error check of the compile, and no settings.
- The response file input does not run the generators.
