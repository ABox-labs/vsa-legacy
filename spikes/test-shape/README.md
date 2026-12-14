# Spike: the architecture check as a test

The architecture check can run as one NUnit test, with no analyzer, no `State/` files, no JSON, no PDB and no binding by namespace. The spike binds types to parts by folder, finds uses in method bodies, and gives the expected findings for a small sample app. Rules that combine ("the last match wins") still need one shared evaluator.

## Context

- **Problem:** the current check uses four forms: statement, compiled model, JSON data and evaluator. Two processes share the JSON files.
- **Question:** can the rule statements carry the rule logic, as in ArchUnitNET and NetArchTest?
- **Purpose:** show the shape with the least code, and find what does not fit.
- **Output:** a running sample, and the fit of each planned feature in `FIT.md`.

## Flow

All steps run in the test process.

```mermaid
flowchart LR
    G["Generator (compile)"] -->|writes| A["TypeSource attributes"]
    D["Define"] --> B["Bind"]
    A --> B
    I["IL reader"] --> B
    B --> C["Check: rule records"]
    C --> F["Findings"]
```

| Step | Time | Code |
|---|---|---|
| Define | Test start | `Definition` |
| Generator | Each compile of the app | `TypeSourceGenerator` |
| Bind | Test start, one time | `Architecture.Bind` |
| IL reader | During the bind | `TypeReader` |
| Check | After the bind | `IRule.Check` of each rule |

- **Define:** `Define` builds the part tree, and `Rules` builds the rule records.
- **Generator:** it writes `[assembly: TypeSource("Sample.Note", "Features/Notes/Domain/Note.cs")]` for each type declaration.
- **Bind:** it matches each path to the part tree. Each group folder gives one `Instance`, for example `Feature` "Notes".
- **IL reader:** it reads signatures, attributes and method bodies. The uses in lambdas, `async` methods and iterators go to their owner type.

## Rules

A rule is a record. Its parameters are data, and the record owns its check.

```csharp
rules.For<Feature>().Denies<Feature>().InOther<Feature>();   // UseRule(Feature, Feature, InOther(Feature), Allow: false)
rules.For<Feature>().Uses<Domain>().InOther<Feature>();      // the last match wins: this permits Domain
rules.For<Slice>().Denies<Slice>().InOther<Slice>();
rules.For<Domain>().Must(t => t.Type.IsSealed, "be sealed"); // a predicate, with a required description
```

| Rule kind | Check |
|---|---|
| `MustRule` | Owns its check, one type at a time |
| `UseRule` | Data only. `UsePolicy` selects the last match |

## Sample app

All files of `sample/App/` use the namespace `Sample`. Thus the binding can come only from the folders.

| Type | Part | Finding |
|---|---|---|
| `ListNotesHandler` | `Features/{Feature}/Slices/{Slice}` | Uses another slice, in a method body |
| `PayHandler` | `Features/{Feature}/Slices/{Slice}` | Uses another slice, in an `async` lambda |
| `PayHandler` | `Features/{Feature}/Slices/{Slice}` | None for `Note`: the second rule permits it |
| `Invoice` | `Features/{Feature}/Domain` | Not sealed |

`PayHandler` is a partial type in two files. The generator writes one attribute for each file.

## Run

1. Go to `spikes/test-shape/`.
2. Run `dotnet test sample/Tests/Tests.csproj`.

The spike has its own `Directory.Build.props`, `Directory.Packages.props`, `global.json` and `.editorconfig`. Thus no build setting of the repository applies.

## Limits of the spike

- `Arch` targets `net10.0`, not `netstandard2.0`. Unity is not tested.
- The bind keeps the first file of a partial type.
- The spike has no `External` parts, no helpers that follow their user and no folder aliases.
- `FIT.md` lists the planned features that the spike does not cover.
