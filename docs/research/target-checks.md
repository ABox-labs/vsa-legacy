# Proposal: target checks in the architecture definition

Status: proposal, 2026-11-30. No code change.

## Summary

The architecture definition states the host targets (for example Unity 6000.6) and the limits of each target, as typed C# records. A part of the app says which targets it runs on, and the rule engine checks each limit after the build, with the same findings, codes and output as the other architecture rules. A limit that only a real player can show has an evidence record, so a session with no Unity knows what is verified and what is not.

## 1. Model

**The target model: a part runs on targets, and each target has limits**

```mermaid
flowchart LR
    P["Part (Kernel/Domain)"] -->|runs on| T["Target (Unity6000_6)"]
    T -->|has| L["Limit (NoCodeGeneration)"]
    C["TargetCheck (model rule)"] -->|checks| L
    E["Evidence (player check)"] -->|proves| L
    X["External (MsExtensions)"] -->|supports| T
    C -->|writes| F["Finding UMP0205xx"]
```

| Term | Meaning |
|---|---|
| Target | A host runtime with limits: `Unity6000_6`, `UnityCompiler`, `DotNet8` |
| Limit | One fact that code on a target must obey. A typed record |
| Platform limit | A limit of the technology. It never changes |
| Stack limit | A limit of our stack choice: a package version, a DI container |
| Evidence | The result of a check that only the real host can do |
| Exception | A part that the definition permits to use a restricted API |

### Fit with the requirements

| Requirement | How the proposal obeys it |
|---|---|
| M1 findings in build output | `TargetCheck` is a model rule of the check job |
| M3 one source of truth | Targets and limits are definition code. Docs and JSON come from it |
| M9 generic core | `Target` and `TargetLimit` are in `Umpire.Architecture`. Unity records are data |
| M16 managed files | The engine writes the target tables and the JSON |
| W7 one API shape | `RunsOn` and `Excepts` are `RuleBook` statements, as `Are` and `OnlyIn` |
| W10 no strings | Targets, limits and APIs are types and expressions |
| W20 any property | Adds framework, reference versions and member calls |

## 2. Definition API

A target is a concept record. A later version derives from the earlier version and changes only its differences.

```csharp
public record Unity6000_6 : Target {
    protected override void Limits(LimitBook limits) {
        limits.Add<NetStandard20Only>().And<ExtensionsAtMost8>().And<NoCodeGeneration>().And<CloseGenericTypes>();
    }
}
```

Each limit is a record with a kind, a reason and its checked facts:

```csharp
public sealed record NoCodeGeneration : ApiLimit {
    public override LimitKind Kind => LimitKind.Platform;
    public override string Reason => "IL2CPP compiles ahead of time and has no JIT";

    protected override void Apis(ApiList apis) {
        apis.Namespace<AssemblyBuilder>();
        apis.Member<LambdaExpression>(e => e.Compile());
    }
}

public sealed record CloseGenericTypes : ApiLimit {
    public override LimitKind Kind => LimitKind.Platform;
    public override LimitMode Mode => LimitMode.Restricted;
    public override string Reason => "IL2CPP has code only for the generic forms that the build sees";
    public override IReadOnlyList<Evidence> Evidence => [Player.Check("make-generic:Loose")];

    protected override void Apis(ApiList apis) {
        apis.Member<Type>(t => t.MakeGenericType(default!));
        apis.Member<MethodInfo>(m => m.MakeGenericMethod(default!));
        apis.Member(() => Activator.CreateInstance(default(Type)!));
    }
}
```

An architecture assigns targets to parts and permits the exceptions:

```csharp
protected override void Rules(RuleBook rules) {
    rules.For<Kernel>().RunsOn<Unity6000_6>();
    rules.For<Hosts.Web>().RunsOn<DotNet9>();
    rules.For<Composition>().Excepts<CloseGenericTypes>();
}
```

An `External` states the targets that it supports:

```csharp
public sealed record MsExtensions : External {
    public override string Assembly => "Microsoft.Extensions";
    protected override void Supports(TargetSupport support) => support.On<Unity6000_6>();
}
```

| Statement | Effect |
|---|---|
| `RunsOn<T>()` | The limits of `T` apply to the part |
| `Excepts<L>()` | The part can use the APIs of `L` |
| `LimitMode.Forbidden` | No exception. The default |
| `LimitMode.Restricted` | Only parts with `Excepts<L>()` |

A part that runs on a target uses only parts and externals that also support it (target flow). Thus a Unity part cannot use a part that runs only on `DotNet9`.

## 3. Limit kinds and checks

**Each limit kind reads one fact of the engine**

| Kind | Example | Fact | Code |
|---|---|---|---|
| Framework | `netstandard2.0` only | `TargetFrameworkAttribute` of the DLL | `UMP020501` |
| Reference version | `Microsoft.Extensions` 8.0 at most | Assembly references of the DLL | `UMP020502` |
| API | No `System.Reflection.Emit` | IL body uses with member signatures | `UMP020503` |
| Language | C# 9 in `Assets/` | `LangVersion` of the compile facts | `UMP020504` |
| Target flow | A Unity part uses a `DotNet9` part | Binding and `RunsOn` | `UMP020505` |
| Evidence | Struct generics in DI on IL2CPP | Evidence record | `UMP020506` |

`UMP020501` to `UMP020505` are errors. `UMP020506` is a warning: a limit has no evidence record, or its record failed.

A finding names the limit and its reason (W5):

```text
Pipeline.cs(89,46): error UMP020503: Pipeline in Kernel uses Activator.CreateInstance(Type), restricted by CloseGenericTypes on Unity6000_6: IL2CPP has code only for the generic forms that the build sees. Remove the call, or add rules.For<Kernel>().Excepts<CloseGenericTypes>().
```

### Engine changes

| Area | Change |
|---|---|
| Facts | Target framework and reference versions of each DLL |
| Facts | Parameter types in `BodyUse`, so overloads differ |
| Definition | `Target`, `TargetLimit`, `ApiLimit`, `LimitBook`, `RunsOn`, `Excepts`, `Supports` |
| Compiled data | `definition.json` holds the targets, limits and assignments |
| Model rule | `TargetCheck`, codes `UMP0205xx` in `RuleCodes` |
| Tool | `umpire targets show <target> --json` |

The trial with BannedApiAnalyzers on the portable layers found 12 calls of `MakeGenericType`, `MakeGenericMethod` and `Activator.CreateInstance`. It found no call of `Reflection.Emit`, `Expression.Compile` or `Type.GetType(string)`. With this proposal, the 12 calls need `Excepts<CloseGenericTypes>()` on their parts (`Composition`, `Messages`, `Config`).

## 4. Evidence

Some limits are true only in a real player: IL2CPP generic code, linker stripping, DI guards. The engine cannot prove them from the DLL.

**Evidence goes from the player check into the definition repository**

```mermaid
flowchart LR
    A["il2cpp-check.ps1 (vsa-unity)"] -->|writes| R["CHECK lines"]
    R --> U["umpire targets record"]
    U -->|writes| J["targets/evidence/Unity6000_6.json"]
    J --> C["TargetCheck"]
    C -->|writes| W["UMP020506 warning"]
```

Each evidence record holds:

- The check name, for example `make-generic:Loose`.
- The result: pass or fail.
- The Unity version, the Umpire version and the commit.
- The date of the run.

The current `Net8EngineTests` and `AnalyzerLoadTests` are evidence of the kind "test". They stay as tests, and the limit names them.

## 5. Use and delivery

| Who | What they get |
|---|---|
| Template build | All `UMP0205xx` findings on the framework parts |
| vsa-unity build | The same rules on the game DLLs (`ScriptAssemblies`, through `umpire.check.references`) |
| Cloud session, no Unity | The C# target records, `umpire targets show --json`, the evidence files |
| Human reader | `docs/unity.md` and the "Runtime targets" table of `docs/requirements.md`, generated |

vsa-unity adds `UnityAssets : Unity6000_6` with the C# 9 language limit, for the code in `Assets/`.

### Phases

| Phase | Content | Replaces |
|---|---|---|
| P1 | `Target`, `RunsOn`, framework and reference limits, target flow, `targets show`, generated tables | `PortableTargetTests`, `PortableReferenceTests`, `AnalyzerRoslynTests` |
| P2 | API limits, member signatures, `Excepts`, exceptions for the 12 calls | The BannedApiAnalyzers trial |
| P3 | Evidence records, `targets record`, `UMP020506` | The manual record in `GENERICS.md` |
| P4 | `UnityAssets` in vsa-unity, API scan of third-party DLLs | None |

`KernelReflectionTests` stays a use rule: `Umpire.Kernels` denies the `ConfigLibraries` external. It is a design rule, not a target limit.

## 6. Non-goals

- **No BannedApiAnalyzers package.** It is a second list of rules (M3), it uses strings (W10), and it reads only source. Come back if: we want IDE errors before the build. Then the engine can generate `BannedSymbols.txt` from the API limits (M16).
- **No separate profile file (`unity.toml`).** It is a second source of truth (M3).
- **No UnityNuGet registry.** It checks only packaging, and it refuses preview versions. Come back if: Umpire ships non-preview versions to a UPM registry.
- **No Unity run in each session.** A Unity license and install are not in cloud sessions. Evidence records replace it.

## 7. Open questions

1. Lowest Unity version: 6000.0 LTS (Roslyn 4.3) or 6000.6 (Roslyn 4.10)? The analyzer entry needs Roslyn 4.10 today.
2. Where do the Unity target records ship: in `Umpire.Definition`, or in a package `Umpire.Targets`?
3. Where do the evidence files live: in vsa-template or in vsa-unity?
4. When is an evidence record old: at each Umpire release, or when a type that uses the limit changes?
5. GameCI for the player checks in CI: is a Unity license secret acceptable?
