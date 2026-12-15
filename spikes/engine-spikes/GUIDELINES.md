# Guidelines for the next check engine

These guidelines control the spikes of the next check engine. The engine reads the compile of an app in one process, binds each type to its element, and runs rules that a separate definition gives. The current engine of this repository is not a constraint: the spikes examine the design space again.

## Context

- **Problem:** the current engine sends facts and definitions as files between the analyzer and an after-build process. This has many parts and many files.
- **Purpose:** find the simplest engine that checks the architecture of an app, with the native approaches of Roslyn and MSBuild.
- **Expected output:** spikes that each show one flow from end to end, and a decision for each open question.
- **Terms:** a **concept** is a named group of types, for example `Feature` or `Handlers`. The current project calls it a part. An **element** is a concept or a type. "Element" is a temporary name.

## Guidelines

1. **Native first.** Use the native approaches of Roslyn and MSBuild, or the approaches of larger libraries, for example Stryker.NET and Basic.CompilerLog. Find why each library made its choice, because its use case can differ from ours. Stryker.NET must emit a DLL, and we only read.
2. **Minimal, but clear.** Write minimal code: no validation, no indirection, no extension points. Keep acceptable shapes: if a small object gives more clarity than a single line, use the object.
3. **One process, the exact compile.** Keep all data in memory: no `State/` files, no JSON, no PDB. Take the inputs of the compile from the real build, and never guess them.
4. **The framework walks, the rules decide.** The engine reads the code once. Each rule is a record with its data and its decision.
5. **Rules name elements.** A rule names a concept or a type. The engine binds each concept to its types (see "Binding").
6. **Rules are normal C# with real types.** A rename in the IDE also changes the rules.
7. **Outgoing uses first.** A type knows what it uses. This is not a requirement, but it probably makes the engine simpler.

**Code of a spike**

- **Clear structure.** Give each spike one clear entry point. Keep composition, execution and logic in separate small files, not in one large file. This adds some files and lines, but each part is smaller and easier to follow.
- **No comments.** Use names and structure to make the code clear.
- **No IDE dependency.** Use no property, target or file that belongs to one IDE, for example `BuildingInsideVisualStudio` of Visual Studio.
- **Output outside the source.** Each spike writes its build output and its generated files, for example binlogs, to its own folder under the `artifacts/` folder of the group. No `bin/`, `obj/` or `artifacts/` folder is inside a project folder. The build file of the group sets this with `UseArtifactsOutput` and `ArtifactsPath`.
- **Base and approaches.** The shared parts of all spikes are in `base/`, and each approach is one folder in `approaches/`.
- **No global references.** Turn off `ImplicitUsings`, and write no `global using`. Each file names its own `using` directives.

## Expectations

| Item | Expectation |
|---|---|
| When it runs | On request, from a command or a tool |
| Place of control | The `umpire` tool, a new design |
| Unit tests | Optional host, not required |
| Speed | Seconds are acceptable |
| Current code | Not a constraint |

## Rules for each spike

- **Minimal, with separation of concerns.** State which project, system or element does each job, and where each piece of logic lives.
- **The sample app.** Run each spike against `spikes/engine-spikes/base/sample-app/`, and measure the time of each step. The sample app has 3 types in 2 projects and no framework code, so all spikes use the same small input.
- **A report.** Report what works, what fails, and the size of the code.
- **The expectation check.** Run `base/expect/verify.sh`. Each approach must give each expected finding, and no finding that must not appear.

## Checks

The engine must make these checks possible. Each check applies to each kind of type: class, record, struct, interface, enum and delegate. No check limits an element to one kind.

| Check | Example question |
|---|---|
| Kind | Is element X a class, record or struct? |
| Modifier | Is element X public, sealed or static? |
| Uses | Does element X use Y? |
| Exposes | Does element X expose Y? |
| Depends on | Does element X depend on Y? |
| Place | Is element X in path P? |
| Count | Does path P have N elements X? |
| Method | Does element X have method M? |
| Name | Is element X named like N? |
| Attribute | Does element X have attribute A? |
| Field | Does element X have variable or field V? |
| Inheritance | Does type T1 inherit type T2? |
| Generic argument | Does type T have a generic argument T2? |

| Term | Meaning |
|---|---|
| Uses | Any reference in a signature or a body |
| Exposes | A reference in a public signature, for outside code |
| Depends on | Uses, directly or through other types |

A protected member does not expose.

The engine must also give two maps:

| Map | Direction | Use |
|---|---|---|
| Bind | Type ↔ concepts | Rules on concepts |
| Expected place | Concept and instance → path | Place check, scaffolding |

- **Bind:** it works in both directions: the concepts of a type, and the types of a concept. A type can match more than one concept, for example a handler in the feature `Billing`. See "Binding".
- **Expected place:** it starts from a concept, because scaffolding has no type yet. Example: a new handler of the feature `Notes` goes to the path of `Handlers` in `Notes`.

## Binding

A concept has one or more conditions. Each type that matches the conditions is a type of the concept. A rule on a concept thus always applies to types. "Place" and "path" are working definitions.

| Condition | Example |
|---|---|
| Another type | Each child of `Handler` |
| Place | Under the concept `Feature` |
| Name | A name that ends with `Handler` |
| Path | Under `Src/Things/` |

Example: a rule on a concept gives a finding on a type.

```csharp
concept<X>().Under("Src/Things/");     // X: each type under Src/Things/
rules.For<X>().Denies<Y>();            // X must not use the type Y

// Src/Things/A.cs
public class A { public Y y; }
```

```mermaid
flowchart LR
    A["A in Src/Things/A.cs"] -->|matches| X["Concept X"]
    A -->|uses| Y["Type Y"]
    X -->|denies| Y
    A -.-> F["Finding on A"]
```

1. `A` is a type of `X`, because its path matches the condition of `X`.
2. `A` uses `Y`, through the field `y`.
3. The rule denies `X` the use of `Y`.
4. Thus the engine reports a finding on `A`, in `Src/Things/A.cs`.

## Rule shape

The spikes use new, simple classes. They do not use the classes of the current Umpire, also if a name is the same, for example `Architecture` or `Concept`.

### Concepts

A concept is a record. Its properties are its binding conditions. The idea comes from the current Umpire (`src/architecture/Concepts/Concept.cs`), but the record is new and simple.

```csharp
public sealed record Notes : Concept;                                        // path: the folder Notes/
public sealed record Storage : Concept { public override string Folder => "Storage"; }
public sealed record Stores : Concept { public override IReadOnlyList<Type> OfTypes => [typeof(IStore<>)]; }
public sealed record Services : Concept { public override string NameEndsWith => "Service"; }
```

| Property | Condition | Default |
|---|---|---|
| `Folder` | Path | The record name |
| `OfTypes` | Another type | None |
| `NameStartsWith`, `NameEndsWith` | Name | None |
| `Assembly` | The assembly of a DLL | None |

### Definition

The rules of an architecture live in one definition class. The class is the one place to read the architecture. It is a new, simple class: it only keeps the rules together.

```csharp
public sealed class SampleArchitecture : Architecture {
    protected override void Rules(RuleBook rules) {
        rules.For<Notes>().Denies<Storage>();
    }
}
```

### Rules

A rule names a type or a concept on each side. The examples use the types of `spikes/engine-spikes/base/sample-app/`, inside `Rules` of the definition class.

```csharp
rules.For<NoteService>().Denies<NoteStore>();          // type → type
rules.For<Notes>().Denies<NoteStore>();                // concept → type
rules.For<NoteService>().Denies<Storage>();            // type → concept
rules.For<Notes>().Denies<Storage>();                  // concept → concept
rules.For<Notes>().Denies<Storage>().And<Note>();      // a chain: more targets
rules.For(typeof(Notes)).Denies(typeof(IStore<>));     // Type parameters, also for open generics
```

- **Concept or type.** If the type argument derives from `Concept`, it is a concept. Each other type argument is a type of the app.
- **Chain.** `And<T>()` adds one more target to the same rule.
- **`Type` parameters.** Each generic method has a form with a `Type` parameter. An open generic type, for example `IStore<>`, and a static class, for example `JsonConvert`, have only this form.

## Project layout

The rules can live in any project that works. For an app with more than one runtime project, the expected layout is N + 2 projects:

| Project | Count | Contains |
|---|---|---|
| Source | N | The app code |
| Rules | 1 | The definition and the rules |
| Framework | 1 | The engine core |

## Kinds of code

| Kind | Treatment |
|---|---|
| Same project | Full facts. The spikes test this kind |
| Other project, same source | Full facts, one unit with the project |
| DLL that we build | Full facts; a sibling file gives paths |
| DLL of a vendor | One element, with no internal facts |

Only the first kind is in the spikes now. The design must not block the other three.

## Desired outcome

- **Few files that are not code:** few build files, no dependency on `bin/` output, no PDB.
- **One place of control:** one central place controls the engine and the checks.
- **One definition, many uses:** the same definition also gives scaffolding, layouts, configuration and documentation later. Thus the definition must expose its elements and rules as data.
- **Custom rules:** each project or architecture can have its own rules. Thus the rule definition is separate from the core.
- **No reinvention:** use what larger projects and libraries already proved.

## Non-goals

- **Architecture errors in the editor.** Reason: the check runs on request.
- **Unity.** Reason: it needs a separate input, later.
- **Generated code in the compile.** Reason: it takes most of the read time, and no check needs it now.

## Open questions

1. **The unit of a check.** Which projects make one unit? Both forms are probably necessary, by configuration: all the projects of the source, or the projects under one part. Find the limits and the costs of each form.
2. **A vendor DLL as one element.** How does a rule name it: by assembly name, by namespace, or both? More use cases are necessary.
3. **A DLL that we build.** Is a sibling file necessary at all? The build of that DLL already checked its own rules, so the app may treat it as one element, as a vendor DLL. If an app rule needs its internals, find what the checks need, and keep the file as small as possible.
