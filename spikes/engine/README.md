# Spike: the next check engine

This spike has only the parts that the engine spikes chose (PR #817):

- **Fact source:** the compiler arguments from one MSBuild call (approach `msbuild-args`).
- **Entry:** the nearest `.umpireconfig` gives the root and the architecture. The app needs no rules project.
- **DLL folders:** a generator writes the folder of each visible type into the DLL (decision D2).

## Folders

| Folder | Content |
|---|---|
| `engine/` | The engine and the rules code |
| `engine/definition/` | The definition API (`Architecture`, `Concept`, `RuleBook`) and the rules, which check themselves |
| `engine/tool/` | The `umpire` tool: the config, the MSBuild call, the check context and the report |
| `engine/tool/msbuild/` | `UmpireArgs.proj` and `UmpireArgs.targets`, the two MSBuild files of the tool |
| `engine/path-generator/` | The folder generator. It writes only public types, and the protected nested types of public types |
| `engine/packs/sample-pack/` | A pack: three concepts and three rules, with no app types |
| `app/` | The app: Notes, Storage, `Architecture/` (the rules of the app, in addition to the rules of the pack) and `.umpireconfig` |
| `externals/` | `Shared.dll`, a DLL with folder data, and its source. `build.sh` builds it with the generator |
| `scripts/expect/` | The 22 expected cases and `verify.sh` |
| `scripts/scale/` | `make.sh` makes an app with N Storage projects, and `run.sh` times the tool on 2 and 21 projects |

The three build files at the root stop the build settings of the repository. All build output goes to `artifacts/`.

## How the check runs

```
umpire check [folder] [--architecture "<type>, <assembly>"]
→ the nearest .umpireconfig at or above the folder: the root and umpire.architecture
→ each *.csproj below the root (not bin/, obj/ or a folder that ends with ~)
→ one MSBuild call: restore, build, then the csc arguments, the reference paths and the output of each project
→ the architecture type from an output or a reference of the app
→ Roslyn compilations → facts → check → report
```

The flag `--architecture` replaces the key of `.umpireconfig` for one run.

## Rules

Each fluent call adds a step to one object. Nothing runs until the check.

```csharp
rules.For<Services>().Under<Notes>().Denies<Note>();
rules.For<Storage>().OfType<JsonSerializerContext>().Denies<Note>();
rules.For<Storage>().Denies<Notes>().InOther<Modules>();
```

Each extension point is one base class:

| Base | A new class adds | Examples |
|---|---|---|
| `Selector` | A test on one type | `TypeSelector`, `ConceptSelector`, `Under`, `OfType`, `InGroup` (`InSame`, `InOther`) |
| `Rule` | A rule: a descriptor with its own check | `Denies`, `Uses` |

- Each feature is one file in `engine/definition/Features/`: the class and its fluent method, as an extension method of `RuleBuilder`.
- A side of a rule is one selector. `And` widens it (`AnyOf`), and `Under` or `OfType` narrows it (`AllOf`). The step applies to the side that the chain names last: the subject after `For`, the target after `Denies` or `Uses`.
- When a rule checks a target, the context holds the subject type (`CheckContext.Subject`). Thus a selector such as `InOther` compares the target with the subject.
- `Rule.Check(context)` runs the rule alone.
- A `Group` is a concept whose instances are its subfolders. `InSame` and `InOther` compare the instances of the subject and the target.
- The rules read Roslyn symbols (`INamedTypeSymbol`) and `typeof(T)`. Roslyn is in the root definition package. A pack only writes rule statements.
- `Denies` gives findings. `Uses` gives no finding yet: the check of uses that no rule allows is not in the spike.

## Results

`scripts/expect/verify.sh` runs the tool on `app/` two times.

| Run | Result |
|---|---|
| The app architecture | 21 of 22 expected cases, 25 rules, 42 findings. Generated code is the one miss |
| The pack architecture (`--architecture`) | 3 rules, 5 findings |

The findings of the first 18 rules are the same lines as the findings of `msbuild-args` in PR #817.

`scripts/scale/run.sh` gives these times, from three warm runs. The app has the pack architecture.

| Projects | Build and arguments | Facts | Findings |
|---|---|---|---|
| 2 | 1.9 s | 1.0 s | 4 |
| 21 | 6.4 s | 1.2 s | 80 |

The tool of PR #817 gives the same findings and about the same times on the same apps: 2.4 s and 7.3 s for the build and the arguments. "Build and arguments" includes the incremental build of each project.

## Limits

- A regular expression reads `umpire.architecture`. The real tool uses the TOML reader of `.umpireconfig`.
- The tool does not skip test projects.
- `ReferencePath` gives the implementation DLL of a project reference. For a package with a `ref/` folder, it gives a reference assembly, and the tool cannot run it.
- Generated code is not checked.

## Run

1. Run `scripts/expect/verify.sh`.
2. Run `scripts/scale/run.sh`.
3. To check the app by hand, go to `app/` and run `dotnet run --project ../engine/tool -- check`.
