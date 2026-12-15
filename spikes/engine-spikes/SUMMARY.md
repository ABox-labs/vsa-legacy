# Summary of the engine spikes

All six approaches check rules in one project, across projects, on an owned DLL and on an external DLL. A concept of an owned DLL that binds by folder works only in `analyzer`, but only because its hook also compiles the owned DLL from its source (`AUDIT.md`, issue B). The recommended approach is still `msbuild-args`: it uses only native MSBuild and Roslyn and it is the fastest.

## Context

- **Problem:** the next check engine must read the code of an app. The guidelines (`GUIDELINES.md`) ask for native approaches, or the approaches of the big libraries.
- **Method:** each approach is one fact source (`IFactSource`). The rules, the runner and the sample app are the same for each approach, so the results compare directly.
- **Sample app:** 4 types in 3 projects and one NuGet package (`base/sample-app/`). `Notes` and `Storage` are the sources. `Shared` is an owned DLL: `Storage` references it, but the check does not read its source. Newtonsoft.Json is the external DLL.
- **Expected result:** 10 rules and 19 findings with lines. A DLL with no PDB has no lines, so for `reflection` the expected result is 9 different findings.

## Results

| Spike | Findings | Time (s) | Same project | Other project | Owned DLL | External DLL |
|---|---|---|---|---|---|---|
| `build-log` | 17 of 19 | 3.55 | ✓ | ✓ | Types only | ✓ |
| `msbuild-args` | 17 of 19 | 2.48 | ✓ | ✓ | Types only | ✓ |
| `workspace` | 17 of 19 | 4.52 | ✓ | ✓ | Types only | ✓ |
| `buildalyzer` | 17 of 19 | 2.71 | ✓ | ✓ | Types only | ✓ |
| `reflection` | 8 of 9, no lines | 3.39 | ✓ | ✓ | Types only | ✓ |
| `analyzer` | 19 of 19 | 1.76 | ✓ | ✓ | From source | ✓ |

- **Time:** the time of the fact source and the check. The build of the rules (1.5 to 2 s) and the load (2 s) are the same for each approach, so they are not in the table. For `analyzer`, it is the time of the whole sample build with the analyzer (1.46 s with no analyzer), and the analyzer also needs an earlier build of the rules. The runs shared one machine, so compare the times only roughly.
- **Same project:** `NoteService` uses `Note`.
- **Other project:** `NoteStore` in `Storage` uses `Note` of `Notes`, by type and by concept.
- **Owned DLL:** `NoteStore` uses `Clock` of `Shared`. "Types only" means that the rule on the type `Clock` works, but the rule on the concept `SharedLibrary` (folder `Shared/`) does not: the DLL has no paths.
- **External DLL:** `NoteStore` uses `JsonConvert` of Newtonsoft.Json. The rule on the type and the rule on the concept `Json`, which binds by assembly, both work.

## What the DLLs show

- **The use of DLL types works everywhere.** A rule that names a DLL type matches by its full name. This needs no data from the DLL.
- **A concept of a DLL works by assembly.** The condition `Assembly` binds all types of a DLL as one element. It works for an external DLL and for an owned DLL, in all six approaches.
- **A concept that binds by folder needs the paths of the DLL.** No approach reads them from a DLL that is already built. `analyzer` passes only because its hook compiles `Shared` from its source again ("From source" in the table). The other approaches would need a sibling file or a generator in the owned DLL.
- **Thus a sibling file is probably not necessary.** If an owned DLL is one element, by assembly, the rules see its types and its concept with no extra data. A folder concept inside an owned DLL is necessary only if a rule must see its internal parts.

## Limits that the DLL rules found

- **A static class cannot be a type argument in C#.** `Denies<JsonConvert>()` does not compile, so the rule uses `Denies(typeof(JsonConvert))`.
- **The rules project must copy its package DLLs** (`CopyLocalLockFileAssemblies`). Without it, the runner cannot load `JsonConvert` for `typeof`.

| Approach | Lines in findings | `const` uses | Generated code | Read-only |
|---|---|---|---|---|
| `build-log` | Yes | Yes | No | Yes |
| `msbuild-args` | Yes | Yes | No | Yes |
| `workspace` | Yes | Yes | Yes | Yes |
| `buildalyzer` | Yes | Yes | No | Not by default |
| `reflection` | No | No | Yes | Builds again |
| `analyzer` | Yes | Yes | Yes | Builds two times |

## Scale

`base/scale/` measures many projects and many types separately ("projects × types"). The count of projects sets the time, not the count of types. One MSBuild build for all projects removes most of that cost. The full results are in `base/scale/README.md`.

| Spike | 1 × 1 (s) | 1 × 20 (s) | 20 × 1 (s) | 20 × 1 before (s) |
|---|---|---|---|---|
| `build-log` | 3.21 | 3.03 | 5.99 | 31.59 |
| `msbuild-args` | 1.99 | 2.22 | 11.95 | 20.73 |
| `workspace` | 4.63 | 5.03 | 26.39 | 27.08 |
| `buildalyzer` | 2.94 | 3.10 | 21.53 | 20.88 |
| `reflection` | 2.17 | 2.81 | 3.74 | 37.84 |
| `analyzer` | 2.54 | 3.57 | 3.91 | 4.02 |

- `build-log` and `reflection` now use one build for all projects. `msbuild-args` runs its calls in parallel. `workspace` and `buildalyzer` did not change.
- The control `none` gives 0 findings, so the base finds nothing by itself.

## Approaches

<details>
<summary><b>build-log</b> · binlog of a design-time build, Basic.CompilerLog</summary>

- **How:** MSBuild runs the `Compile` target with no `csc` call and writes a binlog. Basic.CompilerLog reads the `csc` arguments from it and makes the compile.
- **Good:** the exact compile, with all options. Basic.CompilerLog does the hard part.
- **Bad:** one more package, and the Roslyn version of all packages must be the same. Roslyn 5.0.0 crashed on the code of this repository.
- **Report:** `approaches/build-log/README.md`.

</details>

<details>
<summary><b>msbuild-args</b> · csc arguments from MSBuild, the Roslyn parser</summary>

- **How:** `dotnet msbuild -getItem:CscCommandLineArgs` gives the `csc` arguments as JSON. `CSharpCommandLineParser` of Roslyn makes the compile.
- **Good:** only native parts, no binlog, no extra package. The fastest compile of the Roslyn approaches.
- **Bad:** one `dotnet msbuild` process for each project, about 0.7 s each. Calls in parallel can cut this.
- **Report:** `approaches/msbuild-args/README.md`.

</details>

<details>
<summary><b>workspace</b> · MSBuildWorkspace, the official Roslyn API</summary>

- **How:** `MSBuildWorkspace` opens the projects in an out-of-process build host and gives each compile. `Microsoft.Build.Locator` is not necessary.
- **Good:** the least code, and the API of `dotnet format`, Roslynator and DocFX. The compile includes the output of the generators.
- **Bad:** the start of the build host is slow. On the projects of this repository, the load does not stop: the analyzer `ProjectReference` with `AdditionalProperties` repeats with no end. The global property `UmpireNoAnalyzer=true` fixes it.
- **Report:** `approaches/workspace/README.md`.

</details>

<details>
<summary><b>buildalyzer</b> · Buildalyzer, the input of Stryker.NET</summary>

- **How:** Buildalyzer runs a design-time build and gives the sources, references and symbols. The spike makes the compile as Stryker.NET does.
- **Good:** a known library, used by a large tool.
- **Bad:** the default targets `Clean;Build` deleted the output of the sample app. The spike must use `Compile` and set `NonExistentFile` itself. `Microsoft.Build` brings package vulnerability warnings. The compile uses only part of the options.
- **Report:** `approaches/buildalyzer/README.md`.

</details>

<details>
<summary><b>reflection</b> · DLL with Mono.Cecil, as ArchUnitNET and NetArchTest</summary>

- **How:** the sources build again with a generator, added by `CustomAfterMicrosoftCommonTargets`. The generator writes the path of each type into an `AssemblyMetadata` attribute. Mono.Cecil reads the types and the IL of the DLLs.
- **Good:** the fastest fact read (0.08 s), and no Roslyn at check time.
- **Bad:** three times the code. No lines, no `const` uses, and the IL also shows uses in members that the compiler makes. A partial type gets only its first path.
- **Report:** `approaches/reflection/README.md`.

</details>

<details>
<summary><b>analyzer</b> · a Roslyn analyzer inside the build, as NsDepCop</summary>

- **How:** `CustomAfterMicrosoftCommonTargets` adds the analyzer to the build. The findings are build warnings. A generator in the analyzer writes the paths into the DLLs, so another project can read them.
- **Good:** findings in the normal build output, and in the IDE.
- **Bad:** the rules reference the app, so the analyzer loads the rules from an earlier build: two builds, `--no-incremental`, and the compiler server caches the rules. The Roslyn version must be the version of the SDK compiler; with a newer one the analyzer does not run, and no error shows. The analyzer targets `net10.0`, so .NET Framework hosts cannot load it.
- **Report:** `approaches/analyzer/README.md`.

</details>

## Research

`NONEXISTENTFILE.md`: how the Roslyn approaches force the compile target when a project is up to date. Roslyn `MSBuildWorkspace`, `dotnet watch` and Buildalyzer set the same property. The risk is low.

## Recommendation

1. **Use `msbuild-args`.** It meets each guideline with only native parts, and it is fast.
2. **Keep `workspace` as the alternative.** Use it if the generated code becomes necessary, or if the parallel `dotnet msbuild` calls become a problem.
3. **Do not use `reflection` or `analyzer`.** They lose facts or need two builds, and both need a generator that changes the DLLs of the app.

## Open questions

1. **Generated code.** Only `workspace` includes it. It is a non-goal now. Is it necessary later?
3. **Folder concepts in an owned DLL.** Is a rule on the internal parts of an owned DLL necessary, or is one element by assembly enough?
2. **Many projects.** The scale test shows about 1 s for each project in each approach that runs outside the build. Can one MSBuild call for all projects remove most of this cost? A binlog of one build can hold the compile of each project.
