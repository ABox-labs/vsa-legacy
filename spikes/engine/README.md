# Spike: the next check engine

This spike has only the parts that the engine spikes chose (PR #817):

- **Fact source:** the compiler arguments from one MSBuild call (approach `msbuild-args`).
- **Entry:** the nearest `.umpireconfig` gives the root and the architecture. The app needs no rules project.
- **DLL folders:** a generator writes the folder of each visible type into the DLL (decision D2).

## Folders

| Folder | Content |
|---|---|
| `definition/` | The definition API (`Architecture`, `Concept`, `RuleBook`), the binding and the checker |
| `tool/` | The `umpire` tool: the config, the MSBuild call, the Roslyn facts and the report |
| `tool/msbuild/` | `UmpireArgs.proj` and `UmpireArgs.targets`, the two MSBuild files of the tool |
| `path-generator/` | The folder generator. It writes only public types, and the protected nested types of public types |
| `owned-lib/` | The source of `Shared.dll`. `build.sh` builds it with the generator and copies it to `sample-app/lib/` |
| `packs/sample-pack/` | A pack: three concepts and three rules, with no app types |
| `sample-app/` | Notes and Storage, `lib/Shared.dll`, `Architecture/` (the rules of the app, on top of the pack) and `.umpireconfig` |
| `expect/` | The 14 expected cases and `verify.sh` |
| `scale/` | `make.sh` makes an app with N Storage projects, and `run.sh` times the tool on 1 and 20 projects |

All build output goes to `artifacts/`.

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

`expect/verify.sh` runs the tool on `sample-app/` two times.

| Run | Result |
|---|---|
| The app architecture | 13 of 14 expected cases, 18 rules, 30 findings. Generated code is the one miss |
| The pack architecture (`--architecture`) | 3 rules, 5 findings |

The 30 findings are the same lines as the findings of `msbuild-args` in PR #817.

`scale/run.sh` gives these times, from three warm runs. The app has the pack architecture.

| Projects | Build and arguments | Facts | Findings |
|---|---|---|---|
| 2 | 2.6 s | 1.3 s | 4 |
| 21 | 7.7 s | 1.5 s | 80 |

The tool of PR #817 gives the same findings and the same times (2.4 s and 7.3 s, 1.3 s and 1.5 s) on the same apps. "Build and arguments" includes the incremental build of each project.

## Limits

- A regular expression reads `umpire.architecture`. The real tool uses the TOML reader of `.umpireconfig`.
- The tool does not skip test projects.
- `ReferencePath` gives the implementation DLL of a project reference. For a package with a `ref/` folder, it gives a reference assembly, and the tool cannot run it.
- Generated code is not checked.

## Run

1. Run `expect/verify.sh`.
2. Run `scale/run.sh`.
3. To check the sample by hand, go to `sample-app/` and run `dotnet run --project ../tool -- check`.
