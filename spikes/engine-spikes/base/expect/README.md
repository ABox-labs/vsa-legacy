# Expectation check

`verify.sh` runs each approach on the sample app and checks each case of `expectations.txt`. A case passes if its finding appears when it must appear, and does not appear when it must not appear. The control `none` must fail each "yes" case, because the base finds nothing by itself.

## Cases

Each line of `expectations.txt` is `case|expected|text`. The check searches the output of each approach for the text, with no line number, so `reflection` (which has no lines) uses the same cases.

| Case | What it tests |
|---|---|
| Same project | A use inside one project |
| Other project | A use across projects, by type and by concept |
| Denied direction | No finding for a use that does not exist |
| Owned DLL | A use of a type in `lib/Shared.dll`, by type, by folder and by namespace |
| Owned DLL, other folder | No finding for a folder of the DLL with no use |
| External DLL | A use of Newtonsoft.Json, by type and by assembly |
| `#if` symbols | Code in a defined and an undefined symbol |
| `using` alias | An alias from a `Using` item of the project file |
| Generated code | A use that only the System.Text.Json generator writes |

## Run

1. Go to `spikes/engine-spikes/base/expect/`.
2. Run `./verify.sh`. It takes about 3 minutes.
3. Read the table. The script also writes it to `artifacts/verify/report.md`.
