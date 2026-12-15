# Scale test of the engine spikes

Each approach except `analyzer` costs about 1 s more for each source project: with 20 copies of `Storage`, the fact time is 20 to 38 s. `analyzer` grows only 0.09 s for each project, because it runs inside one normal build that compiles the projects in parallel. The other approaches start one MSBuild build for each project, and this is the main cost.

## Method

- `make.sh <N>` writes a sample with N copies of `Storage` into `artifacts/<N>/`. Each copy is its own project in `Storage/<NN>/`, with the same `NoteStore` in its own namespace. `Notes` and `Shared` are the same as in `../sample-app/`.
- The rules project of the sample references `Notes` and the N copies, so a check reads N + 1 source projects.
- `run.sh <N>` runs all six approaches and writes `artifacts/results-<N>.txt`.
- The rules are the type and concept rules of `../rules/`, with no rule on one copy only. Each copy adds 10 findings (12 for `analyzer`, 5 for `reflection`).

## Fact time (s)

The fact time is the time of the fact source and the check. For `analyzer`, it is the time of the whole build with the analyzer.

| Spike | 1 copy | 5 copies | 10 copies | 20 copies | Per project |
|---|---|---|---|---|---|
| `build-log` | 3.76 | 9.93 | 15.85 | 32.00 | 1.49 |
| `msbuild-args` | 2.53 | 6.47 | 10.95 | 20.37 | 0.94 |
| `workspace` | 4.88 | 8.20 | 14.25 | 25.66 | 1.09 |
| `buildalyzer` | 2.60 | 6.35 | 11.97 | 21.37 | 0.99 |
| `reflection` | 3.14 | 9.35 | 19.46 | 38.11 | 1.84 |
| `analyzer` | 1.88 | 2.02 | 2.98 | 3.51 | 0.09 |

"Per project" is the growth from 1 to 20 copies, divided by 19.

## Findings

| Spike | 1 copy | 5 copies | 10 copies | 20 copies |
|---|---|---|---|---|
| `build-log`, `msbuild-args`, `workspace`, `buildalyzer` | 11 | 51 | 101 | 201 |
| `reflection` | 6 | 26 | 51 | 101 |
| `analyzer` | 13 | 61 | 121 | 241 |

Each count is the expected count.

## What grows, and why

- **One MSBuild build for each project.** `build-log`, `msbuild-args` and `buildalyzer` start one `dotnet` process for each project. `workspace` runs one design-time build for each project in its build host. `reflection` builds each project again with its generator. This costs 0.9 to 1.8 s for each project.
- **The read of the facts is small.** The Roslyn walk takes 1 to 2.4 s for 21 projects. Cecil takes 0.09 s.
- **The runner also grows.** The "load" step goes from 2 s to 11 s, because `RulesProject` starts one `dotnet msbuild -getProperty` process for each project reference. This cost is the same for each approach, so it is not in the table.

## Possible improvements

1. **One MSBuild call for all projects.** A binlog can hold the compile of each project of one build. `build-log` could run one design-time build of the rules project and read all compiles from one log. This is not tested.
2. **One query for the source projects.** The runner can ask MSBuild for the assembly names of all project references in one call.

## Run

1. Go to `spikes/engine-spikes/scale/`.
2. Run `./run.sh 20`. A run with 20 copies takes about 4 minutes.
