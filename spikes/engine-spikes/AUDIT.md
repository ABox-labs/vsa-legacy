# Audit of the shared base

An independent audit found no cheat and no hidden data channel between the spikes. The base finds nothing by itself, and each finding comes from the code that an approach reads. Two claims of the comparison were misleading, and `SUMMARY.md` now states them correctly.

## Context

- **Question:** does the shared base do the work of the approaches, or does a hidden channel let one spike see the results of another?
- **Method:** a review of all code in `base/` and `approaches/` by an agent that did not write it, and experiments in a clean copy of the repository with no `artifacts/` folder.
- **State:** commit `84a64e6e`.

## Results

| Concern | Verdict |
|---|---|
| The base does the work of the approaches | Clean; one limit to the comparison (A) |
| A hidden channel between spikes | Clean; one minor script issue (C) |
| A workaround that makes a check pass | Clean; one claim was wrong (B), one minor issue (D) |
| Each finding comes from the approach | Clean |

## Experiments

- **No facts:** with a fact source that returns no facts, the check gives 0 findings (`approaches/none/` keeps this as a control).
- **Change test:** with the use of `Clock` removed from `NoteStore.cs`, each approach lost each "uses Clock" finding: 17 → 15 for the 4 Roslyn approaches, 8 → 7 for `reflection`, 19 → 15 for `analyzer`.
- **Output of other spikes:** after `reflection` and `analyzer` ran, the base `Shared.dll` and `Notes.dll` had no path attributes. Each generator writes only to the output folder of its own approach.
- **Compiler server:** with one rule removed, `analyzer` gave 18 findings with the server still running, and 18 after a shutdown. The server loaded the new rules.
- **Clean state:** the first runs gave 17, 17, 17, 17, 8 and 19 findings, the same as `SUMMARY.md`.

## Issues

- **A. Four approaches share one reader.** `build-log`, `msbuild-args`, `workspace` and `buildalyzer` all use `base/roslyn/`, so their findings are the same by construction. They differ only in how they get the compile inputs. The sample has no `#if` symbols, aliases or generated code, so it cannot show a difference in those inputs.
- **B. The owned DLL result of `analyzer` is not a property of the approach.** `CustomAfterMicrosoftCommonTargets` is a global property, so the analyzer hook also compiles `Shared` from its source and writes paths into it. Thus `analyzer` reads the source of the owned DLL, which the sample intends to prevent.
- **C. The compiler server can keep old rules.** `base/scale/run.sh` shut the server down only after the analyzer run. Fixed: it also shuts the server down before the run.
- **D. Fixed values in the analyzer hook.** `approaches/analyzer/Umpire.targets` gives the rules folder, the rules name and the root of the sample. The scale script replaces them. A real tool must get them from the rules project, as the runner does.

## Proposed fixes

1. Add sample cases that depend on the compile options: an `#if` symbol, a `using` alias and a type from a generator.
2. Make `Shared` a DLL that is built before the check, with no hook, and that the sources reference as a file or as a local package.
