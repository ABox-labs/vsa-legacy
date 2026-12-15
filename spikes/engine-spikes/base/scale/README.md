# Scale test of the engine spikes

The count of projects sets the time, not the count of types. With one MSBuild build for all projects, `build-log` reads 21 projects in 6.0 s and `reflection` in 3.7 s, close to `analyzer` (3.9 s). Before this change, each approach outside the build started one build for each project and took 20 to 38 s.

## Method

- `make.sh <projects> <types>` writes a sample into `spikes/engine-spikes/artifacts/scale/p<P>-t<T>/`. It has P copies of the `Storage` project in `Storage/<NN>/`, each with T copies of `NoteStore` (`NoteStore01` and more). `Notes` and `Shared` are the same as in `../sample-app/`.
- The rules project of the sample references `Notes` and the P copies, so a check reads P + 1 source projects.
- `run.sh <projects> <types>` runs all six approaches and writes `artifacts/scale/results-p<P>-t<T>.txt`.
- `run-all.sh` runs the three standard cases (1 × 1, 1 × 20, 20 × 1), then `report.sh`, which writes `artifacts/scale/report.md`.
- The rules are the type and concept rules of `../rules/`. Each copy of `NoteStore` adds 10 findings (12 for `analyzer`, 5 for `reflection`).

## After the speed changes

Three approaches and the runner now use fewer MSBuild processes:

- `build-log`: one design-time build of the entry project, so one binlog holds the compile of each project.
- `reflection`: one build of all sources through the entry project.
- `msbuild-args`: the `-getItem` calls run in parallel.
- The runner: two MSBuild calls for all source projects, not one call for each project.

`workspace` and `buildalyzer` did not change.

| Spike | 1 × 1 (s) | 1 × 20 (s) | 20 × 1 (s) | 20 × 1 before (s) |
|---|---|---|---|---|
| `none` | 0.01 | 0.01 | 0.01 | Not measured |
| `build-log` | 3.21 | 3.03 | 5.99 | 31.59 |
| `msbuild-args` | 1.99 | 2.22 | 11.95 | 20.73 |
| `workspace` | 4.63 | 5.03 | 26.39 | 27.08 |
| `buildalyzer` | 2.94 | 3.10 | 21.53 | 20.88 |
| `reflection` | 2.17 | 2.81 | 3.74 | 37.84 |
| `analyzer` | 2.54 | 3.57 | 3.91 | 4.02 |

- **Load of the runner with 21 projects:** 2.3 s, before 11 to 12 s.
- **Findings:** the same expected counts as before. `none` is the control with no facts, and it gives 0 findings.
- An audit agent ran builds on the same machine during this run, so the times can be a little high.

The tables below are from before the speed changes.

## Projects or types

The cases are "projects × types". All finding counts are the expected counts.

| Spike | 1 × 1 (s) | 1 × 20 (s) | 20 × 1 (s) |
|---|---|---|---|
| `build-log` | 3.56 | 4.08 | 31.59 |
| `msbuild-args` | 2.71 | 2.52 | 20.73 |
| `workspace` | 4.98 | 4.72 | 27.08 |
| `buildalyzer` | 2.93 | 3.10 | 20.88 |
| `reflection` | 3.27 | 3.62 | 37.84 |
| `analyzer` | 2.01 | 2.17 | 4.02 |

- **Fact time:** the time of the fact source and the check. For `analyzer`, it is the time of the whole build with the analyzer.
- **Findings:** 11, 201 and 201 for the three cases (13, 241 and 241 for `analyzer`; 6, 101 and 101 for `reflection`).
- **Load of the runner:** 2.2 s for one project, 11 to 12 s for 21 projects. It is the same for each approach, so it is not in the table.

## Growth with more projects

An earlier run measured 1, 5, 10 and 20 projects, with 1 type each.

| Spike | 1 | 5 | 10 | 20 | Per project |
|---|---|---|---|---|---|
| `build-log` | 3.76 | 9.93 | 15.85 | 32.00 | 1.49 |
| `msbuild-args` | 2.53 | 6.47 | 10.95 | 20.37 | 0.94 |
| `workspace` | 4.88 | 8.20 | 14.25 | 25.66 | 1.09 |
| `buildalyzer` | 2.60 | 6.35 | 11.97 | 21.37 | 0.99 |
| `reflection` | 3.14 | 9.35 | 19.46 | 38.11 | 1.84 |
| `analyzer` | 1.88 | 2.02 | 2.98 | 3.51 | 0.09 |

The times are in seconds. "Per project" is the growth from 1 to 20 projects, divided by 19.

## What grows, and why

- **One MSBuild build for each project.** `build-log`, `msbuild-args` and `buildalyzer` start one `dotnet` process for each project. `workspace` runs one design-time build for each project in its build host. `reflection` builds each project again with its generator. This costs 0.9 to 1.8 s for each project.
- **The read of the facts is small.** The Roslyn walk takes 1 to 2.4 s for 21 projects. Cecil takes 0.09 s.
- **The runner also grows.** The "load" step goes from 2 s to 11 s, because `RulesProject` starts one `dotnet msbuild -getProperty` process for each project reference. This cost is the same for each approach, so it is not in the table.

## Possible improvements

1. **One MSBuild call for all projects.** A binlog can hold the compile of each project of one build. `build-log` could run one design-time build of the rules project and read all compiles from one log. This is not tested.
2. **One query for the source projects.** The runner can ask MSBuild for the assembly names of all project references in one call.

## Run

1. Go to `spikes/engine-spikes/base/scale/`.
2. Run `./run-all.sh` for the three standard cases. It takes about 6 minutes.
3. To test one case, run `./run.sh <projects> <types>`, for example `./run.sh 5 10`.
4. Run `./report.sh` to see one table of all cases that ran.
