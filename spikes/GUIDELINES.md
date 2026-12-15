# Guidelines for the next check engine

These guidelines control the spikes of the next check engine. The engine reads the compile of an app in one process, binds each type to its element, and runs rules that a separate definition gives. The current engine of this repository is not a constraint: the spikes examine the design space again.

## Context

- **Problem:** the current engine sends facts and definitions as files between the analyzer and an after-build process. This has many parts and many files.
- **Purpose:** find the simplest engine that checks the architecture of an app, with the native approaches of Roslyn and MSBuild.
- **Expected output:** spikes that each show one flow from end to end, and a decision for each open question.
- **Term:** an **element** is a concept or a type. A **concept** is a named group of types, for example `Feature` or `Handlers`. The current project calls it a part.

## Guidelines

1. **Native first.** Use the native approaches of Roslyn and MSBuild, or the approaches of larger libraries, for example Stryker.NET and Basic.CompilerLog. Find why each library made its choice, because its use case can differ from ours. Stryker.NET must emit a DLL, and we only read.
2. **Minimal, but clear.** Write minimal code: no validation, no indirection, no extension points. Keep acceptable shapes: if a small object gives more clarity than a single line, use the object.
3. **One process, the exact compile.** Keep all data in memory: no `State/` files, no JSON, no PDB. Take the inputs of the compile from the real build, and never guess them.
4. **The framework walks, the rules decide.** The engine reads the code once. Each rule is a record with its data and its decision.
5. **Rules name elements.** A rule names a concept or a type. The engine maps each concept to its types. The default map is by folder, and other maps can come later.
6. **Rules are normal C# with real types.** A rename in the IDE also changes the rules.
7. **Outgoing uses first.** A type knows what it uses. This is not a requirement, but it probably makes the engine simpler.

## Expectations

| Item | Expectation |
|---|---|
| When it runs | On request, from a command or a tool |
| Unit tests | Optional host, not required |
| Speed | Seconds are acceptable |
| Current code | Not a constraint |

## Rules for each spike

- **Minimal, with separation of concerns.** State which project, system or element does each job, and where each piece of logic lives.
- **A real app.** Run it on a real app, for example `tests/Fixtures/Notes`, and measure the time of each step.
- **A report.** Report what works, what fails, and the size of the code.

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

The engine must also give two maps:

| Map | Direction |
|---|---|
| Bind | Type T → element E |
| Expected place | Type T → expected path P |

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

## Open questions

1. **Where the rules live.** In the app project, a separate rules project, or a package? The spikes must examine this.
2. **Meaning of "uses", "exposes" and "depends on".** A proposal:
   - **Uses:** any reference in a signature or a body.
   - **Exposes:** a reference in a public or protected signature.
   - **Depends on:** uses, directly or through other types.
3. **Map of a concept to its types.** The default is by folder. Which other maps are necessary: base type, name or attribute?
