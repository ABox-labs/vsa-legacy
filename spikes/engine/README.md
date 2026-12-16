# Spike: the next check engine

This spike has only the parts that the engine spikes chose (PR #817):

- **Fact source:** the compiler arguments from one MSBuild call (approach `msbuild-args`).
- **Entry:** the nearest `.umpireconfig` gives the root and the architecture. The app needs no rules project.
- **DLL folders:** a generator writes the folder of each visible type into the DLL (decision D2).

## Folders

| Folder | Content |
|---|---|
| `engine/` | The engine and the rules code |
| `engine/definition/` | The definition API (`Architecture`, `Concept`, `RuleBook`), the binding and the checker |
| `engine/tool/` | The `umpire` tool: the config, the MSBuild call, the Roslyn facts and the report |
| `engine/tool/msbuild/` | `UmpireArgs.proj` and `UmpireArgs.targets`, the two MSBuild files of the tool |
| `engine/path-generator/` | The folder generator. It writes only public types, and the protected nested types of public types |
| `engine/packs/sample-pack/` | A pack: three concepts and three rules, with no app types |
| `app/` | The app: Notes, Storage, `Architecture/` (the rules of the app, in addition to the rules of the pack) and `.umpireconfig` |
| `externals/` | `Shared.dll`, a DLL with folder data, and its source. `build.sh` builds it with the generator |
| `scripts/expect/` | The 14 expected cases and `verify.sh` |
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

## Results

`scripts/expect/verify.sh` runs the tool on `app/` two times.

| Run | Result |
|---|---|
| The app architecture | 13 of 14 expected cases, 18 rules, 30 findings. Generated code is the one miss |
| The pack architecture (`--architecture`) | 3 rules, 5 findings |

The 30 findings are the same lines as the findings of `msbuild-args` in PR #817.

`scripts/scale/run.sh` gives these times, from three warm runs. The app has the pack architecture.

| Projects | Build and arguments | Facts | Findings |
|---|---|---|---|
| 2 | 2.4 s | 1.2 s | 4 |
| 21 | 6.9 s | 1.5 s | 80 |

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
