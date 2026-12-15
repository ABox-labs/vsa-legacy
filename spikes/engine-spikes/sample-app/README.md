# Sample app for the spikes

Each spike runs against this app. It has one function, "add a note", in 5 small files, with no framework and no Umpire code.

```mermaid
flowchart LR
    P["Program"] --> S["NoteService"]
    S -->|uses| N["Note"]
    S -->|uses| T["NoteStore"]
    T -->|implements| I["IStore&lt;Note&gt;"]
    T -->|uses| N
```

| File | Type | Facts for the checks |
|---|---|---|
| `Notes/Note.cs` | `Note` | Record, sealed, public |
| `Notes/NoteService.cs` | `NoteService` | Uses `NoteStore`; exposes `Note` |
| `Storage/IStore.cs` | `IStore<T>` | Generic interface |
| `Storage/NoteStore.cs` | `NoteStore` | Implements `IStore<Note>`; not sealed |
| `Program.cs` | Top-level code | The entry point |

The folders `Notes/` and `Storage/` are the places for the concept checks. For example, a rule "`Notes` must not use `Storage`" gives one finding: `NoteService` uses `NoteStore`.

## Run

1. Go to `spikes/engine-spikes/sample-app/`.
2. Run `dotnet run`. The app writes `hello`.
