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

An architecture fills a `RuleBook` in `DefineRules`. `For` starts a rule, and each later call adds to it.

```csharp
protected override void DefineRules(RuleBook rules) {
    rules.For<Services>().Under<Notes>().Denies<Note>();
    rules.For<Storage>().Denies<Notes>().InOther<Modules>();
}
```

| Type | Job |
|---|---|
| `RuleBook` | Creates and stores the rules. `For<T>()` creates a rule with its first selector |
| `Rule` | The statement: a subject `Scope` and one `Descriptor`. A step on a `Rule` changes the subject |
| `Descriptor` | The check, with a target `Scope`. A step on a descriptor changes the target. `DenyDescriptor` and `UseDescriptor` are the first two |
| `Scope` | One side: names (`For`, `Denies` and `And` add them; any one matches) and selectors (each one must match) |
| `Selector` | A test on one type: `IsType`, `IsConcept`, `UnderSelector`, `OfTypeSelector`, `InGroupSelector` |

To add a part, write one file with its class and its fluent steps:

| Part | Class | Steps |
|---|---|---|
| A verb | A `Descriptor` with its `Check` | One extension on `Rule`, for example `Denies<T>(this Rule rule) => rule.Then(new DenyDescriptor(typeof(T)))` |
| A selector | A `Selector` with its `Matches` | One extension for each side where it is allowed: on `Rule`, on `Descriptor`, or both |

- The type of the chain sets the side. `InSame` and `InOther` have steps only on `Descriptor`, so they do not compile on the subject.
- A selector that is allowed on both sides has two one-line steps. A source generator can write them later.
- The rules read Roslyn symbols (`INamedTypeSymbol`) and `typeof(T)`. Roslyn is in the root definition package. A pack only writes rule statements.
- `DenyDescriptor` gives findings. `UseDescriptor` gives no finding yet: the check of uses that no rule allows is not in the spike.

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
