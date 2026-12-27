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

## Building the 1.2.2 session-persistence update

The original instructions above apply to v1.0.0. For v1.2.2 use `src/SessionPersistence/` and the .NET 6 SDK. Build `Controls/NestRecords.Controls.csproj` and `Patcher/Patcher.csproj` with `--configfile NuGet.Config`, setting `-p:GameDir` to your installed game path if needed. Run the patcher with three arguments: the exact Incremental Records Test2 mod DLL (SHA-256 is pinned in `Patcher/Program.cs`), the updated controls DLL, and a new output mod DLL. The patcher refuses a different input layout. This version is not built from the v1.0.0 release DLL. Do not modify original game files. For validation, run the `SmokeTest` console project against the release ZIP's two-DLL layout or adjust its helper reference to your staged Controls DLL. See the current release README for details. Version 1.2.2 replaces the detached clone with a parent-aware native Drag Surface clone; the source in this directory is the latest version. Older versions remain available under their tags.
