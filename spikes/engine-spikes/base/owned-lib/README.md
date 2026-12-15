# Owned DLL for the sample app

This folder holds the source of `Shared`, a DLL that we build and control. The sample app does not reference this project: it references the built file `../sample-app/lib/Shared.dll`. Thus no approach can read or compile the source of `Shared`.

| Path | Contains |
|---|---|
| `Shared/Time/Clock.cs` | `Clock`, namespace `SampleApp.Shared.Time` |
| `Shared/Format/Formatter.cs` | `Formatter`, namespace `SampleApp.Shared.Format` |
| `PathGenerator/` | The generator that writes the path of each type into the DLL |

The generator writes one attribute for each type, for example `[assembly: AssemblyMetadata("Umpire.Path:SampleApp.Shared.Time.Clock", "Time/Clock.cs")]`. Only this build runs it. The checks read the attributes from the built DLL. See `../../DLL-SCOPE.md`.

## Build the DLL again

1. Go to `spikes/engine-spikes/base/owned-lib/`.
2. Run `./build.sh`. It builds `Shared` in Release and copies `Shared.dll` to `../sample-app/lib/`.
3. Commit the new `Shared.dll`.
