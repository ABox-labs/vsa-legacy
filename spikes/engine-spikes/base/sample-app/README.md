# Sample app for the spikes

Each spike runs against this app. It has 4 types in 3 projects and one NuGet package, with no framework and no Umpire code. Each spike thus shows how it reads one project, another project, an owned DLL and an external DLL.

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
    subgraph Shared ["Shared.csproj: owned DLL"]
        C
    end
    subgraph Json ["Newtonsoft.Json: external DLL"]
        J
    end
```

| File | Type | Kind of code |
|---|---|---|
| `Notes/Note.cs` | `Note` | Source |
| `Notes/NoteService.cs` | `NoteService` | Source |
| `Storage/NoteStore.cs` | `NoteStore` | Source |
| `Shared/Clock.cs` | `Clock` | Owned DLL |

- `Storage.csproj` references `Notes.csproj`, `Shared.csproj` and Newtonsoft.Json.
- The rules project references only `Notes` and `Storage`, so these two are the sources of the check. The check reads `Shared` only as a DLL.
- Each path is relative to this folder, the common root of the projects.

## Build

1. Go to `spikes/engine-spikes/base/sample-app/`.
2. Run `dotnet build Storage/Storage.csproj`. It also builds `Notes`.
