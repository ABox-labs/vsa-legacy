# Spike: the check engine

The `umpire` tool checks `spikes/sample-app/` against the rules of `spikes/sample-rules/` in 7 s, and 1.7 s of this is the compile. All 6 rule shapes of `spikes/GUIDELINES.md` give findings, and the binding works in both directions. The engine has 249 lines in 19 files, and the tool has 96 lines in 6 files.

## Projects

```mermaid
flowchart LR
    T["Tool: umpire"] -->|references| F["Framework"]
    R["sample-rules"] -->|references| F
    R -->|references| A["sample-app"]
    T -->|"builds, loads"| R
    T -->|"compiles"| A
```

| Project | Job |
|---|---|
| `engine/Framework` | The definition API and the engine core |
| `engine/Tool` | The entry point: `umpire check <rules project>` |
| `sample-rules` | The concepts and the rules of the sample app |
| `sample-app` | The code that the check reads |

The source projects of a check are the project references of the rules project, except the framework.

## Flow

| Step | Code | Time |
|---|---|---|
| Build the rules project | `RulesProject.Build` | 2.9 s |
| Find the sources, load the rules | `RulesProject`, `RulesLoader` | 1.8 s |
| Make the definition | `Architecture.Build` | 0.01 s |
| Compile the source | `ProjectCompiler` | 1.7 s |
| Read the facts | `FactReader`, `UseReader` | 0.7 s |
| Bind and check | `Bindings`, `DeniesRule` | 0.01 s |

- **Find the sources:** `dotnet msbuild -getItem:ProjectReference` and `-getProperty`, the native MSBuild queries. Each query is one process, so this step is slow.
- **Compile:** a design-time build of the `Compile` target with its own `obj/umpire/` folder, then Basic.CompilerLog. No generators run.
- **Bind:** `Bindings` maps a type to its concepts (`ConceptsOf`) and a concept to its types (`TypesOf`). A rule type maps to its symbol by its full name.

## Framework parts

| Folder | Files | Lines | Job |
|---|---|---|---|
| `Definition/` | 8 | 85 | `Architecture`, `Concept`, `RuleBook`, `DeniesRule` |
| `Compile/` | 2 | 28 | The compile of a project |
| `Facts/` | 4 | 62 | The types, their paths and their uses |
| `Binding/` | 2 | 42 | Types ↔ concepts |
| `Checking/` | 3 | 32 | One run of the check |

## Result on the sample app

| Type | Path | Concepts |
|---|---|---|
| `Note` | `Notes/Note.cs` | `Notes` |
| `NoteService` | `Notes/NoteService.cs` | `Notes`, `Services` |
| `IStore` | `Storage/IStore.cs` | `Storage`, `Stores` |
| `NoteStore` | `Storage/NoteStore.cs` | `Storage`, `Stores` |

The 6 rules give 14 findings, one for each line with a denied use. Example:

```
Notes/NoteService.cs(5): NoteService uses NoteStore: Notes must not use Storage
```

## Decisions in the spike

- **Default folder.** A concept with no other condition binds by the folder with its own name. A concept with a type or name condition has no folder condition.
- **Conditions join.** A type must match all the conditions of a concept.
- **A type includes its children.** `Denies(typeof(IStore<>))` also denies `NoteStore`, which implements it. `OfTypes` also includes the type itself, so `IStore` is in `Stores`.
- **One finding for each line.** A use on two lines gives two findings.

## Run

1. Go to `spikes/engine/`.
2. Run `dotnet run --project Tool -- check ../sample-rules/SampleRules.csproj`.
