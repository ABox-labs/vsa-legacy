# Owned DLL for the sample app

This folder holds the source of `Shared`, a DLL that we build and control. The sample app does not reference this project: it references the built file `../sample-app/lib/Shared.dll`. Thus no approach can read or compile the source of `Shared`.

## Build the DLL again

1. Go to `spikes/engine-spikes/base/owned-lib/`.
2. Run `./build.sh`. It builds `Shared` in Release and copies `Shared.dll` to `../sample-app/lib/`.
3. Commit the new `Shared.dll`.
