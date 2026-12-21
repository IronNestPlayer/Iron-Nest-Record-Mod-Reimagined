# Building Reimagined

This repository contains the C# changes and a version-specific Mono.Cecil build tool. The tool applies the changes to the original compiled mod. It does not reconstruct the entire upstream source tree.

1. Install Python 3.10 or newer and the .NET 8 runtime with `dotnet` on PATH.
2. Extract the original [Custom Records v1.0.3](https://www.nexusmods.com/ironnest/mods/15?tab=files) into a separate directory. Use the original DLL from its Mods folder. The build checks SHA-256 before applying any changes.
3. In the repository root, run the following with your original DLL path.

```powershell
python build.py "C:\path\to\original\Mods\IronNestFCS.CustomRecords.dll"
```

The first run retrieves pinned packages from NuGet and verifies their hashes. The build uses temporary files and outputs the installable player ZIP under `dist`. The game folder is never needed. To publish, attach the player ZIP to release tag `v1.0.0`. Keep the dependency notices and TagLibSharp library source included.

The controls target .NET 6. The builder runs on .NET 8. The original input hash and package hashes are in `build.py`. The builder depends on the exact original method layout. Review the patches before porting to another version.

## Smoke test

Load one record in Calibration Fire. Add a second file and press F8. Verify that the first vinyl stays put and F9 lists both. A second scan should report zero new candidates. Move one file out, stop playback, put down the record and press Shift + F8. Verify F9 lists one disc. Change scenes to confirm the manual mode resets.
