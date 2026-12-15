# Spike: the check engine from the build log

The `umpire` tool checks the two projects of `../sample-app/` against the rules of `Rules/` in 8 s, and 2.8 s of this is the compile. All 6 rule shapes of `../GUIDELINES.md` work, also across the two projects, and the binding works in both directions. The engine has 268 lines in 21 files, and the tool has 96 lines in 6 files.

## Projects

```mermaid
flowchart LR
    T["Tool: umpire"] -->|references| F["Framework"]
    R["Rules"] -->|references| F
    R -->|references| A["sample-app"]
    T -->|"builds, loads"| R
    T -->|"compiles"| A
```

| Project | Job |
|---|---|
| `Framework` | The definition API and the engine core |
| `Tool` | The entry point: `umpire check <rules project>` |
| `Rules` | The concepts and the rules of the sample app |
| `../sample-app` | The code that the check reads |

The source projects of a check are the project references of the rules project, except the framework. Each path is relative to the common folder of the source projects.

## Flow

| Step | Code | Time |
|---|---|---|
| Build the rules project | `RulesProject.Build` | 1.6 to 2.6 s |
| Find the sources, load the rules | `RulesProject`, `RulesLoader` | 2.1 s |
| Make the definition | `Architecture.Build` | 0.01 s |
| Compile the 2 sources | `ProjectCompiler` | 2.8 s |
| Read the facts | `FactReader`, `UseReader` | 0.7 s |
| Bind and check | `Bindings`, `DeniesRule` | 0.01 s |

- **Find the sources:** `dotnet msbuild -getItem:ProjectReference` and `-getProperty`, the native MSBuild queries. Each query is one process, so this step is slow.
- **Compile:** the design-time build of Visual Studio for the `Compile` target, then Basic.CompilerLog. `BuildingInsideVisualStudio=true` with `BuildingProject=false` adds a file that does not exist to the inputs of the compile, so MSBuild runs the target also when the project is up to date. No generators run.
- **Bind:** `Bindings` maps a type to its concepts (`ConceptsOf`) and a concept to its types (`TypesOf`). Each compile has its own symbols for a type, so the engine compares types by their full metadata name (`TypeKey`).

## Framework parts

| Folder | Files | Lines | Job |
|---|---|---|---|
| `Definition/` | 8 | 85 | `Architecture`, `Concept`, `RuleBook`, `DeniesRule` |
| `Compile/` | 2 | 28 | The compile of a project |
| `Facts/` | 4 | 62 | The types, their paths and their uses |
| `Binding/` | 3 | 51 | Types ↔ concepts, the type key |
| `Checking/` | 4 | 42 | One run of the check, the source root |

## Result on the sample app

| Type | Path | Concepts |
|---|---|---|
| `Note` | `Notes/Note.cs` | `Notes` |
| `NoteService` | `Notes/NoteService.cs` | `Notes`, `Services` |
| `NoteStore` | `Storage/NoteStore.cs` | `Storage` |

The 6 rules give 9 findings, one for each line with a denied use. `For(typeof(Notes)).Denies(typeof(NoteStore))` gives 0 findings, because `Notes` cannot reference `Storage`. Example of a use across the two projects:

```
Storage/NoteStore.cs(6): NoteStore uses Note: Storage must not use Notes
```

## Decisions in the spike

- **Default folder.** A concept with no other condition binds by the folder with its own name. A concept with a type or name condition has no folder condition.
- **Conditions join.** A type must match all the conditions of a concept.
- **A type includes its children.** A rule on a type also applies to each type that derives from it. `OfTypes` also includes the type itself.
- **One finding for each line.** A use on two lines gives two findings.

## Run

1. Go to `spikes/engine-spikes/build-log/`.
2. Run `dotnet run --project Tool -- check Rules/Rules.csproj`.
