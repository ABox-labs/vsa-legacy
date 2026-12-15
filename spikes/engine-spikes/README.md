# Engine spikes

Each folder is one approach to the next check engine, or a shared part of all approaches. `GUIDELINES.md` gives the rules that each spike follows. The trials from before the guidelines are in `spikes/engine-trials/`.

| Folder | Contains |
|---|---|
| `sample-app/` | The one small app that each spike checks |
| `build-log/` | The engine from a design-time build log (Basic.CompilerLog) |

The build files of this folder (`Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, `global.json`, `.editorconfig`) cut each spike off from the build settings of the repository, and give each spike its own `artifacts/` folder for its output.
