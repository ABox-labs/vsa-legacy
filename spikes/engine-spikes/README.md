# Engine spikes

Each approach folder is one way to get the facts of the code. All approaches use the same rules, the same runner and the same sample app, so their results compare directly. `SUMMARY.md` compares them. `GUIDELINES.md` gives the rules that each spike follows. The trials from before the guidelines are in `spikes/engine-trials/`.

```mermaid
flowchart LR
    A["Approach: fact source"] -->|TypeFact| R["runner"]
    U["rules"] -->|loads| R
    R -->|uses| D["definition"]
    U -->|references| S["sample-app"]
    A -->|reads| S
```

| Folder | Contains |
|---|---|
| `sample-app/` | The app that each spike checks: 3 types in 2 projects |
| `definition/` | `Architecture`, `Concept`, the rules, the neutral facts and the binding |
| `rules/` | The concepts and the rules of the sample app |
| `runner/` | `umpire check <rules project>`: build, load, read facts, bind, check, report |
| `roslyn/` | The facts from a Roslyn `Compilation`, for the approaches that compile |
| `build-log/` | Approach: design-time binlog, Basic.CompilerLog |
| `msbuild-args/` | Approach: `csc` arguments from MSBuild, Roslyn parser |
| `workspace/` | Approach: `MSBuildWorkspace`, the official Roslyn API |
| `buildalyzer/` | Approach: Buildalyzer, the input of Stryker.NET |
| `reflection/` | Approach: DLL with Mono.Cecil, paths from a generator |
| `analyzer/` | Approach: a Roslyn analyzer inside the build |
| `NONEXISTENTFILE.md` | Research: how the compile target is forced |
| `SUMMARY.md` | The comparison of all approaches, and the recommendation |
| `scale/` | The scale test: up to 21 source projects |

An approach implements one interface, `IFactSource`. Its `Program.cs` gives its fact source to the runner.

The build files of this folder cut each spike off from the build settings of the repository, and give each folder its own `artifacts/` folder for its output.
