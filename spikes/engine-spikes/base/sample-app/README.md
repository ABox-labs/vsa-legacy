# Sample app for the spikes

Each spike runs against this app. It has 2 source projects, an owned DLL and a NuGet package, with no framework and no Umpire code. `Storage` also has cases that depend on the compile options. `../expect/` lists the expected findings.

```mermaid
flowchart LR
    S["NoteService"] -->|uses| N["Note"]
    T["NoteStore"] -->|uses| N
    T -->|uses| C["Clock"]
    T -->|uses| J["JsonConvert"]
    subgraph Notes ["Notes.csproj: source"]
        S
        N
    end
    subgraph Storage ["Storage.csproj: source"]
        T
    end
    subgraph Shared ["lib/Shared.dll: owned DLL"]
        C
    end
    subgraph Json ["Newtonsoft.Json: external DLL"]
        J
    end
```

| File | Contains |
|---|---|
| `Notes/Note.cs`, `Notes/NoteService.cs` | `Note`, and `NoteService`, which uses `Note` |
| `Storage/NoteStore.cs` | `NoteStore`, with the uses and the cases |
| `Storage/NoteJson.cs` | A System.Text.Json context, filled by a generator |
| `lib/Shared.dll` | The owned DLL with `Time/Clock` and `Format/Formatter`, built from `../owned-lib/` |

## Cases in `Storage`

| Case | Code | Expected |
|---|---|---|
| `#if` defined | `STORAGE_AUDIT` uses `Path` | A finding |
| `#if` not defined | `STORAGE_NEVER` uses `File` | No finding |
| `using` alias | `Text` = `StringBuilder`, from the project file | A finding |
| Generated code | The generated part of `NoteJson` uses `JsonTypeInfo<T>` | A finding |

- `Storage.csproj` references `Notes.csproj`, the file `lib/Shared.dll` and Newtonsoft.Json.
- The rules project references only `Notes` and `Storage`, so these two are the sources of the check.
- The `Using` item is a global alias of the project file. It is a test case, so the guideline "no global references" does not apply to it.

## Build

1. Go to `spikes/engine-spikes/base/sample-app/`.
2. Run `dotnet build Storage/Storage.csproj`. It also builds `Notes`.
