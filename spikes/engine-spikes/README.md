# Engine spikes

Each approach folder is one way to get the facts of the code. All approaches use the same base: the same rules, the same runner and the same sample app, so their results compare directly. `SUMMARY.md` compares them, and `GUIDELINES.md` gives the rules that each spike follows. The trials from before the guidelines are in `spikes/engine-trials/`.

```mermaid
flowchart LR
    A["approaches/*: fact source"] -->|TypeFact| R["base/runner"]
    U["base/rules"] -->|loads| R
    R -->|uses| D["base/definition"]
    U -->|references| S["base/sample-app"]
    A -->|reads| S
```

| Path | Contains |
|---|---|
| `SUMMARY.md` | The comparison of all approaches, and the recommendation |
| `GUIDELINES.md` | The rules for each spike |
| `NONEXISTENTFILE.md` | Research: how the compile target is forced |
| `AUDIT.md` | The independent audit of the shared base |
| `DLL-SCOPE.md` | What a consumer app needs from the Umpire DLLs |
| `report/index.html` | The house-style report page of all results |
| `base/` | The shared parts of all approaches |
| `approaches/` | One folder for each approach |
| `artifacts/` | The output of all builds and tests; not in git |

## Base

| Folder | Contains |
|---|---|
| `base/sample-app/` | The app that each spike checks |
| `base/definition/` | `Architecture`, `Concept`, the rules, the neutral facts and the binding |
| `base/rules/` | The concepts and the rules of the sample app |
| `base/runner/` | `umpire check <rules project>`: build, load, facts, bind, check, report |
| `base/roslyn/` | The facts from a Roslyn `Compilation` |
| `base/owned-lib/` | The source of the owned DLL `Shared` |
| `base/expect/` | The expected findings, and the check of each approach |
| `base/scale/` | The scale test: many projects or many types |

## Approaches

| Folder | Approach |
|---|---|
| `approaches/build-log/` | Design-time binlog, Basic.CompilerLog |
| `approaches/msbuild-args/` | `csc` arguments from MSBuild, Roslyn parser |
| `approaches/workspace/` | `MSBuildWorkspace`, the official Roslyn API |
| `approaches/buildalyzer/` | Buildalyzer, the input of Stryker.NET |
| `approaches/reflection/` | DLL with Mono.Cecil, paths from a generator |
| `approaches/analyzer/` | A Roslyn analyzer inside the build |
| `approaches/none/` | Control: no facts, so 0 findings |

An approach implements one interface, `IFactSource`. Its `Program.cs` gives its fact source to the runner. `approaches/analyzer/` is the exception: it runs inside the build.

## Output

The build files of this folder cut each spike off from the build settings of the repository. They send the output of each spike to `artifacts/<group>/<spike>/`, for example `artifacts/approaches/build-log/`. No output folder is inside a project folder.
