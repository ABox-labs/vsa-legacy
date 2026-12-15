# Control: no facts

This control gives no facts to the shared base. With the rules of `base/rules/`, it gives 0 findings, so each finding of an approach comes from the facts that the approach reads, not from the base.

## Files

| File | Job |
|---|---|
| `Program.cs` | The entry point: the shared runner with this fact source |
| `NoFacts.cs` | A fact source that returns no facts |

## Run

1. Go to `spikes/engine-spikes/approaches/none/`.
2. Run `dotnet run -- check ../../base/rules/Rules.csproj`.
3. Expect 0 findings.
