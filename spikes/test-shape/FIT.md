# Fit of the planned features

Almost all planned rules fit the test shape. The classes below are for the reflection source. The source compile (`SourceFacts`) gives each "Generator" fact, and it closes open questions 1, 3, 4 and 5. Ten items need a design decision. The tool scaffolding reads no definition data, so it keeps its function.

[Back to the README](README.md)

## Context

- **Today, the engine runs one architecture rule:** the trait check `UMP020303` (`src/engine/App/Features/Model/Domain/Rules/RuleCodes.cs`). The use rules, counts, matches, name rules and type places are in the definition API, but `docs/architecture-rules.md` marks them "Not checked".
- **Thus the test shape builds these checks for the first time.** It does not move working checks.
- **Sources:** `docs/architecture-engine.md`, `docs/architecture-rules.md`, `docs/check-model.md`, `docs/blocks.md`, `docs/scaffolding.md`, `docs/t3-findings.md`, and `src/tooling/App/Features/Scaffold/`.

## Fit classes

| Class | Meaning |
|---|---|
| Fits | Reflection, IL and paths give the data |
| Generator | The generator must record one more fact |
| Analyzer | A syntax rule. It stays a Roslyn analyzer |
| Open | It needs a design decision |
| Drops | It exists only for the files or the processes |

## Definition and binding

| Feature | Fit | Note |
|---|---|---|
| `Configure`, `Define`, `Rules`, base level first | Fits | Plain C# in the test |
| Roots, groups, blocks, `InParentFolder`, `ExtendedBy` | Fits | Part tree |
| Ownership (`OwnedBy`, `IOwnedBy<T>`) | Fits | Reflection on the definition |
| `PackDefinition` | Fits | Paths |
| Folder binding, deepest part, `SharedFolder` | Fits | Shown in the spike |
| Helper that follows its user or base | Fits | Needs IL uses |
| Partial type in two instances | Fits | One attribute for each file |
| Ignored folders (`bin`, `obj`, `.x`, `x~`) | Fits | Path rule |
| `External` part by assembly name | Fits | Reflection |
| `External` part by namespace | Open | Decision 2 |
| Paths of a block with many projects | Generator | Decision 1 |
| Types of other generators (Razor) | Open | Decision 6 |
| Block discovery (entries, inner blocks) | Open | Decision 7 |
| Folder aliases | Open | Fits in code; decision 8 for config |

## Rules

| Feature | Fit | Note |
|---|---|---|
| `Uses`, `Denies`, `InSame`, `InOther`, `Under` | Fits | The last match wins: `UsePolicy` |
| Boundary, depth, default permission | Fits | Options of the part tree |
| Access (internal or public exposure) | Fits | Reflection on signatures |
| Attributes as uses | Fits | `CustomAttributes` |
| `const`, `nameof` and enum values as uses | Open | Decision 3 |
| `Has`, `HasTypes` and their limits | Fits | Counts on the bound types |
| `Takes`, `TakenBy` | Fits | Meaning is open: decision 9 |
| `OfType(required: true)` | Fits | Reflection on base types |
| Name rules (`NamedAfterGroup` and others) | Fits | `Type.Name` and path |
| Traits, except `Record` on a struct | Fits | Reflection |
| Trait `Record` on a record struct | Generator | Decision 5 |
| Trait `Immutable` | Fits | Generated fields need name rules |
| `Type<T>().OnlyIn<S>()` | Fits | Design is open: decision 9 |
| "No event creation in a presenter" | Fits | IL `newobj` |
| Block places, core and component shapes | Open | Decision 10 |

## Findings, settings and codes

| Item | Fit | Note |
|---|---|---|
| File of a finding | Fits | `TypeSource` path |
| Line of a finding | Open | Decision 4 |
| Severity and mode (`Warn`, `Error`) | Open | Decision 8 |
| App class and kernel match (`UMP0305xx`) | Fits | Reflection |
| Facts, trust and stale files (`UMP0308xx`) | Drops | No files |
| Hook, run and load codes (`UMP0300xx`) | Drops | No process |
| Version check `UMP030401` | Drops | Stays in `umpire doctor` |
| `references`, `--definitions`, `umpire.paths.*` | Drops | Process inputs |
| Code rules `UMP01xxxx` | Analyzer | Syntax rules |

## Scaffolding

The `umpire` tool reads no definition data, no `State/` file and no part tree. `AddKind.Folder` gives the folders `App/Features`, `App/Plugins` and `App/Packs`, and `.umpireconfig` gives only the app folder (`RootProject`). Thus the tool needs no load of the definition DLL.

| Tool part | Change |
|---|---|
| `umpire check` | Runs the test project, not the build hook |
| `umpire init`, package list | No `Umpire.Engine` package |
| `add pack`, its `.umpireconfig` | Drops: it exists for the facts binding |
| `Templates/App/Tests/SampleAppArchitectureTests.cs` | Becomes the check test of a new app |
| Module kinds of a pack variant | Open: the tool must load the definition |

## Open questions

With the source compile, questions 1, 3, 4 and 5 close: the compile gives the paths relative to its root folder, the `const` and `nameof` uses, the lines and the record structs. Question 2 then uses the reference assembly names, as today.

1. **Path base.** Must `TypeSource` record a path relative to the block or to the repository? A bundle DLL merges projects, so a path relative to the project is not sufficient.
2. **`External` by namespace.** Keep the namespace match for `External` parts, or remove it?
3. **Uses that the IL does not keep.** Are `const`, `nameof` and enum values uses? If yes, the generator records them.
4. **Line of a finding.** Is the file sufficient? If not, the generator records the line of each declaration. A line for each use needs a PDB.
5. **Record struct.** Must the generator record the trait, or does a heuristic decide?
6. **Types of other generators.** Our generator does not see their output. How do these types bind?
7. **Block discovery.** One test for each block, or one test that finds the inner and used blocks?
8. **Settings source.** Does the test read `.umpireconfig` for the severities, the ignored folders and the aliases, or does a code API give them?
9. **Meaning of `Takes`, `TakenBy` and type places.** These are open in `docs/t3-findings.md` (F12, F14, F15, F19, F23).
10. **Block places, core and component shapes.** Design them before the first check.
