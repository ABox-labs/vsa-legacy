# Summary of the engine spikes

All six approaches check the sample app with the same rules and give the expected findings. The recommended approach is `msbuild-args`: it uses only native MSBuild and Roslyn, it has the fewest dependencies, and it gets the compile fastest. `workspace` is the second choice: it is the official Roslyn API and has the least code, but it starts more slowly and it waits forever on the projects of this repository.

## Context

- **Problem:** the next check engine must read the code of an app. The guidelines (`GUIDELINES.md`) ask for native approaches, or the approaches of the big libraries.
- **Method:** each approach is one fact source (`IFactSource`). The rules, the runner and the sample app are the same for each approach, so the results compare directly.
- **Sample app:** 3 types in 2 projects (`sample-app/`). The expected result is 9 findings, also across the projects.

## Comparison

| Approach | Findings | Lines | Fact time (s) | Extra packages |
|---|---|---|---|---|
| `build-log` | 9 of 9 | 40 | 3.5 | Basic.CompilerLog |
| `msbuild-args` | 9 of 9 | 61 | 2.3 | None |
| `workspace` | 9 of 9 | 44 | 3.9 to 5.1 | Workspaces.MSBuild |
| `buildalyzer` | 9 of 9 | 64 | 3.1 | Buildalyzer, MSBuild |
| `reflection` | 5 of 5, no lines | 189 | 2.9 | Mono.Cecil, generator |
| `analyzer` | 9 of 9, as warnings | 114 | In the build | Generator |

- **Lines:** the C# lines of the approach folder only. The shared parts add 436 lines: `definition/` 175, `runner/` 156, `roslyn/` 78 and `rules/` 27.
- **Fact time:** the time from the start of the fact source to the facts. The build of the rules (2 to 3 s) and the load (2 to 4 s) are the same for each approach, so they are not in the table. Each time comes from a run while other spikes ran on the same machine, so compare them only roughly.
- **Reflection:** a DLL with no PDB has no lines. Thus the findings on two lines of one type become one finding.

| Approach | Lines in findings | `const` uses | Generated code | Read-only |
|---|---|---|---|---|
| `build-log` | Yes | Yes | No | Yes |
| `msbuild-args` | Yes | Yes | No | Yes |
| `workspace` | Yes | Yes | Yes | Yes |
| `buildalyzer` | Yes | Yes | No | Not by default |
| `reflection` | No | No | Yes | Builds again |
| `analyzer` | Yes | Yes | Yes | Builds two times |

## Approaches

<details>
<summary><b>build-log</b> · binlog of a design-time build, Basic.CompilerLog</summary>

- **How:** MSBuild runs the `Compile` target with no `csc` call and writes a binlog. Basic.CompilerLog reads the `csc` arguments from it and makes the compile.
- **Good:** the exact compile, with all options. Basic.CompilerLog does the hard part.
- **Bad:** one more package, and the Roslyn version of all packages must be the same. Roslyn 5.0.0 crashed on the code of this repository.
- **Report:** `build-log/README.md`.

</details>

<details>
<summary><b>msbuild-args</b> · csc arguments from MSBuild, the Roslyn parser</summary>

- **How:** `dotnet msbuild -getItem:CscCommandLineArgs` gives the `csc` arguments as JSON. `CSharpCommandLineParser` of Roslyn makes the compile.
- **Good:** only native parts, no binlog, no extra package. The fastest compile of the Roslyn approaches.
- **Bad:** one `dotnet msbuild` process for each project, about 0.7 s each. Calls in parallel can cut this.
- **Report:** `msbuild-args/README.md`.

</details>

<details>
<summary><b>workspace</b> · MSBuildWorkspace, the official Roslyn API</summary>

- **How:** `MSBuildWorkspace` opens the projects in an out-of-process build host and gives each compile. `Microsoft.Build.Locator` is not necessary.
- **Good:** the least code, and the API of `dotnet format`, Roslynator and DocFX. The compile includes the output of the generators.
- **Bad:** the start of the build host is slow. On the projects of this repository, the load does not stop: the analyzer `ProjectReference` with `AdditionalProperties` repeats with no end. The global property `UmpireNoAnalyzer=true` fixes it.
- **Report:** `workspace/README.md`.

</details>

<details>
<summary><b>buildalyzer</b> · Buildalyzer, the input of Stryker.NET</summary>

- **How:** Buildalyzer runs a design-time build and gives the sources, references and symbols. The spike makes the compile as Stryker.NET does.
- **Good:** a known library, used by a large tool.
- **Bad:** the default targets `Clean;Build` deleted the output of the sample app. The spike must use `Compile` and set `NonExistentFile` itself. `Microsoft.Build` brings package vulnerability warnings. The compile uses only part of the options.
- **Report:** `buildalyzer/README.md`.

</details>

<details>
<summary><b>reflection</b> · DLL with Mono.Cecil, as ArchUnitNET and NetArchTest</summary>

- **How:** the sources build again with a generator, added by `CustomAfterMicrosoftCommonTargets`. The generator writes the path of each type into an `AssemblyMetadata` attribute. Mono.Cecil reads the types and the IL of the DLLs.
- **Good:** the fastest fact read (0.08 s), and no Roslyn at check time.
- **Bad:** three times the code. No lines, no `const` uses, and the IL also shows uses in members that the compiler makes. A partial type gets only its first path.
- **Report:** `reflection/README.md`.

</details>

<details>
<summary><b>analyzer</b> · a Roslyn analyzer inside the build, as NsDepCop</summary>

- **How:** `CustomAfterMicrosoftCommonTargets` adds the analyzer to the build. The findings are build warnings. A generator in the analyzer writes the paths into the DLLs, so another project can read them.
- **Good:** findings in the normal build output, and in the IDE.
- **Bad:** the rules reference the app, so the analyzer loads the rules from an earlier build: two builds, `--no-incremental`, and the compiler server caches the rules. The Roslyn version must be the version of the SDK compiler; with a newer one the analyzer does not run, and no error shows. The analyzer targets `net10.0`, so .NET Framework hosts cannot load it.
- **Report:** `analyzer/README.md`.

</details>

## Research

`NONEXISTENTFILE.md`: how the Roslyn approaches force the compile target when a project is up to date. Roslyn `MSBuildWorkspace`, `dotnet watch` and Buildalyzer set the same property. The risk is low.

## Recommendation

1. **Use `msbuild-args`.** It meets each guideline with only native parts, and it is fast.
2. **Keep `workspace` as the alternative.** Use it if the generated code becomes necessary, or if the parallel `dotnet msbuild` calls become a problem.
3. **Do not use `reflection` or `analyzer`.** They lose facts or need two builds, and both need a generator that changes the DLLs of the app.

## Open questions

1. **Generated code.** Only `workspace` includes it. It is a non-goal now. Is it necessary later?
2. **Many projects.** `msbuild-args` starts one process for each project. Is a parallel run sufficient for an app with 20 projects, or is one MSBuild call for all projects necessary?
