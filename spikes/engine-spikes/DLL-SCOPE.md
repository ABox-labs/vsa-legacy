# DLL scope: what a consumer app needs from the Umpire DLLs

A consumer app needs two things from the Umpire DLLs. The first is the definition: concepts and rules that it uses and extends. This works in each approach with no extra data, because the definition is normal C# code that the check loads. The second is the part of each kernel type, for example that `CommandHandler<,>` is in `Kernel/Commands`. The VSA rules need this, and no approach can get it from a built DLL today.

## Context

- **Situation:** Umpire ships the core DLLs and the VSA DLLs. A consumer app references them as packages or, in Unity, as plain DLL files.
- **Question:** what must the check know about the content of these DLLs, and what is out of scope?
- **Sources:** `src/packs/Vsa/Definition/VsaDefinition.cs`, `src/packs/Vsa/Kernel/`, the "Binding" section of `docs/architecture-engine.md`, and the consumer repo [vsa-consumer-dotnet](https://github.com/MgCohen/vsa-consumer-dotnet) (samples `03-custom-rules` and `05-pack-variant`).

## Two kinds of DLL content

| Content | Example | Need of the check |
|---|---|---|
| Definition code | `VsaArchitecture`, `Feature`, `Layer`, `Module` | Load and run it |
| Runtime types | `CommandHandler<,>`, `Entity<>`, `Presenter` | Know the part of each type |

### Definition code: in scope, no problem

The consumer extends the definition of the DLL with normal C#:

```csharp
public sealed class RuledArchitecture : VsaArchitecture {                 // 03-custom-rules
    protected override void Rules(RuleBook rules) {
        rules.For<Presenters>().And<Infrastructure>().Under<Feature>().Denies<Plugin>();
    }
}

public record GameFeature : Module { ... }                                 // 05-pack-variant
public record Components : Layer;
```

- The check loads the definition DLL and runs it, so the concepts of the DLL are normal types.
- A consumer concept that derives from a DLL concept (`Components : Layer`) works in the same way.
- Today the current engine writes this definition to JSON. The new shape needs no JSON.

### Runtime types: in scope, the open problem

The VSA rules name kernel parts as targets. The kernel parts are folders inside `Umpire.Vsa.dll`:

```csharp
rules.For<Handler>().Uses<Commands>().And<Events>().And<Requests>().Under<Kernel>();
rules.For<Infrastructure>().Uses<Commands>().And<Events>().And<Requests>();
rules.For<Views>().Uses<Hosts>().Under<Kernel>();
```

- A handler of the app derives from `CommandHandler<,>` of the DLL. With a closed boundary, the use is permitted only if `CommandHandler<,>` binds to `Kernel/Commands`.
- `Kernel/Commands` is a folder, and a built DLL has no folders. This is the failed case "owned DLL, folder concept" of `base/expect/`.
- The current engine solves it with library facts: a `<Assembly>.facts.json` file next to each Umpire DLL, with the source path of each type under `/_/`.

## Cases

The subject of a rule is always consumer source, so it binds by the app folders. The target decides the data that the check needs. The examples use the consumer samples of [vsa-consumer-dotnet](https://github.com/MgCohen/vsa-consumer-dotnet) and the VSA definition.

| Subject → target | DLL type | DLL part |
|---|---|---|
| Consumer type | Case 1 | Case 2 |
| Consumer part | Case 3 | Case 4 |

<details>
<summary><b>Case 1</b> · consumer type → DLL type · works now</summary>

```csharp
rules.For<CounterPresenter>().Denies<JsonFileRepository<,>>();
```

- **Goal:** a consumer type must not use one DLL type.
- **Needs:** the uses of the consumer type, and the key of the DLL type.
- **Source:** the uses come from the source of the consumer. The key comes from the DLL metadata.
- **Status:** available. Tested: "owned DLL, type" and "external DLL, type".
- **To do:** nothing.

</details>

<details>
<summary><b>Case 2</b> · consumer type → DLL part · path attributes</summary>

```csharp
rules.For<CounterPresenter>().Denies<Infrastructure>().Under<Kernel>();
```

- **Goal:** a consumer type must not use the types of one part of a DLL.
- **Needs:** the uses of the consumer type, and the DLL types in `Kernel/Infrastructure`.
- **Source:** the path of each DLL type. A built DLL has no paths.
- **Status:** proven in the spike with path attributes inside the DLL, for a part that names its DLL (`SharedTime`).
- **To do:**
  - The Umpire build writes path attributes into `Umpire.Vsa.dll`.
  - The definition mounts the DLL root at `Kernel/`, as the current engine binds "the body of a placed block". A folder alias can map a DLL folder that has another name.
  - Port `Under` and the part tree of the current API.

</details>

<details>
<summary><b>Case 3</b> · consumer part → DLL type · works now</summary>

```csharp
rules.For<Presenters>().Under<Feature>().Denies<JsonFileRepository<,>>();
```

- **Goal:** the types of a consumer part must not use one DLL type.
- **Needs:** the consumer types in the part, by the app folders, and the key of the DLL type.
- **Source:** the paths of the consumer source, and the DLL metadata.
- **Status:** available. Tested: `Storage` denies `Clock` and `JsonConvert`.
- **To do:** port `Under` and the part tree of the current API.

</details>

<details>
<summary><b>Case 4</b> · consumer part → DLL part · path attributes</summary>

```csharp
rules.For<Handler>().Uses<Requests>().Under<Kernel>();      // JournaledHandler : RequestHandler<,>
```

- **Goal:** the types of a consumer part may use the types of one DLL part. The boundary is closed, so any other use is a finding.
- **Needs:** the consumer types in the part, and the DLL types in `Kernel/Requests`.
- **Source:** the app folders, and the path of each DLL type.
- **Status:** the same as case 2.
- **To do:** the same as case 2.

</details>

<details>
<summary><b>A2</b> · one concept over app paths and DLL paths · mount point</summary>

```csharp
public sealed class CounterPresenter(IBus bus) : Presenter(bus);   // app Presenters uses kernel Presenters
```

- **Goal:** the concept `Presenters` holds both `Features/Counter/Presenters/` of the app and `Kernel/Presenters/` of the DLL, so that `SameConcept = Uses` permits the use.
- **Needs:** the DLL paths in the same path space as the app paths.
- **Source:** the path attributes of the DLL, and a mount point that puts the DLL root at `Kernel/`.
- **Status:** the path attributes are proven. The mount point is a port of the current "body of a placed block".
- **To do:** the mount point in the definition, and the path attributes in `Umpire.Vsa.dll`.

</details>

<details>
<summary><b>A3</b> · a consumer type binds by a DLL base type · works now</summary>

```csharp
public sealed record IncrementRequest : IRequest<IncrementResponse>;   // binds to Requests.Contracts
```

- **Goal:** a consumer type joins a part because of its DLL base type, not its folder.
- **Needs:** the base types of the consumer type.
- **Source:** the source of the consumer, and the DLL metadata for the base types.
- **Status:** available (`OfTypes`). None of the 14 cases tests it now.
- **To do:** add a case to `base/expect/`.

</details>

<details>
<summary><b>B2</b> · two DLLs with parts · mount points</summary>

```csharp
public class GameKernel : VsaKernel;                    // a Game pack that ships as a DLL
game.Add<Systems>().OfType<GameSystem>();
```

- **Goal:** the parts of two DLLs, for example VSA and a Game pack, sit next to each other.
- **Needs:** the paths of both DLLs, and one mount point for each DLL.
- **Source:** the path attributes of each DLL.
- **Status:** a current rule (two matching blocks give an error). A pack as a DLL is not the focus now.
- **To do:** one mount for each DLL, the collision check, and the generator in the build of the pack.

</details>

<details>
<summary><b>B3</b> · a second Umpire DLL with parts · path attributes</summary>

```csharp
rules.For<Contract>().Uses<MessagesParts.Contracts>();   // IBus: Umpire.Messages.Contracts
```

- **Goal:** consumer contracts may use the contracts part of the message component.
- **Needs:** the DLL types in the part `Contracts` of the message component.
- **Source:** the path attributes of the message DLL, and its mount at its own part.
- **Status:** the same as case 2, for a second DLL.
- **To do:** the generator in the build of the message DLL, and its mount point.

</details>

<details>
<summary><b>Vendor DLL</b> · one element by assembly · works now</summary>

```csharp
rules.For<Infrastructure>().Uses<Json>();                // Json: Assembly => "Newtonsoft.Json"
```

- **Goal:** treat a vendor DLL as one element.
- **Needs:** the assembly of each used type.
- **Source:** the DLL metadata.
- **Status:** available. Tested: "external DLL, assembly concept".
- **To do:** nothing.

</details>

## Out of scope

- **The internal uses of a DLL.** The build of the DLL already checked its own rules. The app check reads no use inside `Umpire.Vsa.dll`.
- **A DLL type as the subject of a rule.** A rule of the app never says what `CommandHandler<,>` may use. DLL types are targets only, as an `External` is today.
- **A vendor DLL with structure.** A vendor DLL is one element, by assembly (`Concept.Assembly`), and this already works in each approach.

## Options to bind a type of an Umpire DLL to its part

| Option | Data | Works in |
|---|---|---|
| Namespace of the DLL type | None | All approaches |
| Path attributes in the DLL | Written at the Umpire build | All approaches |
| Types listed in the definition | In the concept records | All approaches |
| Library facts file | `<Assembly>.facts.json` | Current engine only |

- **Namespace:** rejected. A namespace that follows the folder is a style of this code base, not a source of truth, and the check does not validate it. Thus a namespace cannot tell the folder of a type.
- **Path attributes:** a generator in the Umpire build only writes `[assembly: AssemblyMetadata("Umpire.Path:<type>", "<path>")]` into each Umpire DLL. Consumers never run the generator. The `reflection` and `analyzer` spikes already read such attributes. This keeps one binding method, the folder, for all code.
- **Types in the definition:** each kernel concept lists its types, for example `OfTypes => [typeof(CommandHandler<,>)]`. This needs an `Assembly` condition too, so that app types that derive from `CommandHandler<,>` do not bind to the kernel part. Each new kernel type needs a change to the definition.
- **Library facts file:** a file next to each DLL, the method that the guidelines want to remove.

## Spike result

`base/owned-lib/` builds `Shared.dll` with two folders, `Time/` and `Format/`, and the namespaces equal to the folders. A generator in that build writes the path of each type into the DLL. The sample references only the built file.

| Option | Concept | Result |
|---|---|---|
| Path attributes | `SharedTime`: assembly `Shared`, folder `Time` | All approaches ✓ |
| Namespace | `SharedTimeNamespace`: `SampleApp.Shared.Time` | All approaches ✓; not a binding source |
| Negative case | `SharedFormat`: folder `Format`, no use | No finding ✓ |

- The shared Roslyn reader reads the attributes from the referenced DLLs (`base/roslyn/ReferencePaths.cs`). Thus `build-log`, `msbuild-args`, `workspace`, `buildalyzer` and `analyzer` get them with no change of their own.
- `reflection` reads the same attributes with Cecil (`approaches/reflection/ReferencePaths.cs`).
- A concept of a DLL part joins two conditions: `Assembly` selects the DLL, and `Folder` selects the folder inside it.

## Decision

**The DLL stores the folder of each type, and the definition of the DLL maps the folder to the part.**

- The generator in the build of an Umpire DLL writes the folder of each type, relative to the root of the DLL, for example `RequestHandler<,>` → `Requests`. It writes no file name.
- The generator writes only the types that code outside the DLL can see: public types, and protected nested types of public types. Internal and private types are not visible to a consumer; `InternalsVisibleTo` gives access only to the assemblies that it names.
- The consumer loads the definition of the DLL anyway, because it extends it (`VsaArchitecture`). That definition places the parts, for example `kernel.Add<Requests>()`, so it maps each folder to its part. No extra mount statement is necessary.
- A file can move inside its folder with no effect on the consumer.
- **Rejected: the real part in the DLL.** The definition DLL builds after the runtime DLL (it references the kernel types), so the compile of the runtime DLL cannot know the parts. A rewrite of the DLL after the build would be complex and fragile.
- **Rejected: the namespace.** A namespace that follows the folder is a style, not a validated source, so it cannot give the folder of a type.

## Non-goals

- **The namespace as the source of the folder.** Reason: namespaces follow the folders only by style, and nothing validates it.
- **The check in Unity.** Reason: Unity comes later. Path attributes travel inside the DLL, so they do not block it.
- **A pack variant that ships as a DLL.** Reason: not the focus now. It would need the same path attributes as the Umpire DLLs.
