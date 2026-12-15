# Sample app for the spikes

Each spike runs against this app. It has 3 types in 2 projects, with no framework and no Umpire code. The use from `Storage` to `Notes` crosses a project boundary, so each spike also shows if it reads more than one project.

```mermaid
flowchart LR
    S["NoteService"] -->|uses| N["Note"]
    T["NoteStore"] -->|uses| N
    subgraph Notes ["Notes.csproj"]
        S
        N
    end
    subgraph Storage ["Storage.csproj"]
        T
    end
```

| File | Type | Facts for the checks |
|---|---|---|
| `Notes/Note.cs` | `Note` | Record, sealed, public |
| `Notes/NoteService.cs` | `NoteService` | Uses and exposes `Note` |
| `Storage/NoteStore.cs` | `NoteStore` | Uses `Note` of another project; not sealed |

- `Storage.csproj` references `Notes.csproj`. `Notes` cannot use `Storage`.
- The folders `Notes/` and `Storage/` are the places for the concept checks. Each path is relative to this folder, the common root of the two projects.

## Build

1. Go to `spikes/engine-spikes/sample-app/`.
2. Run `dotnet build Storage/Storage.csproj`. It also builds `Notes`.
