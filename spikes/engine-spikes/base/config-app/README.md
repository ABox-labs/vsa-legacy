# Config app: the check with no rules project

`make.sh` writes a copy of `../sample-app/` into `artifacts/config-app/`. The copy has two changes:

- `.umpireconfig` at the root, with the key `umpire.architecture`. It names the pack class `Sample.Pack.SamplePack` in the assembly `Sample.Pack`.
- `Notes.csproj` references `../pack/Pack.csproj`. A real VSA app references its pack package, because its code uses the framework.

The pack in `../pack/` has three concepts and three rules. It does not know the types of the app.

## Run

1. Run `base/config-app/make.sh`.
2. Go to `artifacts/config-app/`, or to a folder below it.
3. Run `dotnet run --project ../../approaches/msbuild-args -- check`.

The expected result is 5 findings: `Storage` uses `Notes` 5 times.
