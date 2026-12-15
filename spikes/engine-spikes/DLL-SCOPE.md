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

- **Namespace:** the kernel namespaces match the kernel folders one to one (`Umpire.Vsa.Commands` is `Kernel/Commands`). A concept condition `Namespace` would bind only the types of a DLL. The app types still bind by folder, so the guideline "no namespace binding for app types" holds. The Umpire build must keep the namespaces equal to the folders, for example with the rule `IDE0130` as an error.
- **Path attributes:** a generator in the Umpire build only writes `[assembly: AssemblyMetadata("Umpire.Path:<type>", "<path>")]` into each Umpire DLL. Consumers never run the generator. The `reflection` and `analyzer` spikes already read such attributes. This keeps one binding method, the folder, for all code.
- **Types in the definition:** each kernel concept lists its types, for example `OfTypes => [typeof(CommandHandler<,>)]`. This needs an `Assembly` condition too, so that app types that derive from `CommandHandler<,>` do not bind to the kernel part. Each new kernel type needs a change to the definition.
- **Library facts file:** a file next to each DLL, the method that the guidelines want to remove.

## Spike result

`base/owned-lib/` builds `Shared.dll` with two folders, `Time/` and `Format/`, and the namespaces equal to the folders. A generator in that build writes the path of each type into the DLL. The sample references only the built file.

| Option | Concept | Result |
|---|---|---|
| Path attributes | `SharedTime`: assembly `Shared`, folder `Time` | All approaches ✓ |
| Namespace | `SharedTimeNamespace`: `SampleApp.Shared.Time` | All approaches ✓ |
| Negative case | `SharedFormat`: folder `Format`, no use | No finding ✓ |

- The shared Roslyn reader reads the attributes from the referenced DLLs (`base/roslyn/ReferencePaths.cs`). Thus `build-log`, `msbuild-args`, `workspace`, `buildalyzer` and `analyzer` get them with no change of their own.
- `reflection` reads the same attributes with Cecil (`approaches/reflection/ReferencePaths.cs`).
- A concept of a DLL part joins two conditions: `Assembly` selects the DLL, and `Folder` selects the folder inside it.

## Recommendation

1. **Use path attributes in the Umpire DLLs.** The data is inside the DLL, so there is no extra file, and folders stay the only binding method. Only the Umpire build runs the generator.
2. **Keep the namespace as the fallback.** It needs no data at all, but it adds a second binding method and depends on a naming rule.

## Non-goals

- **The check in Unity.** Reason: Unity comes later. Path attributes travel inside the DLL, so they do not block it.
- **A pack variant that ships as a DLL.** Reason: not the focus now. It would need the same path attributes as the Umpire DLLs.
