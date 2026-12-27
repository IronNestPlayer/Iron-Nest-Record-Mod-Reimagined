# Iron Nest Record Mod – Reimagined

**v1.2.2 — Session Persistence (MelonLoader 0.7.5)** · Windows · MelonLoader · IRON NEST: Heavy Turret Simulator

[**Download v1.2.2 update**](https://github.com/IronNestPlayer/Iron-Nest-Record-Mod-Reimagined/raw/refs/heads/main/downloads/IronNest-ReimaginedRecords-1.2.1-SessionPersistence.zip) · [v1.0.0 base installer](https://github.com/IronNestPlayer/Iron-Nest-Record-Mod-Reimagined/raw/refs/heads/main/downloads/IronNest-Record-Mod-Reimagined-1.0.0.zip) · [Build instructions](BUILD.md)

**Testing status:** Built against the local Windows game and MelonLoader 0.7.5. The player confirmed the v1.2.2 test build fixed the disc placement and mission-persistence issue. The public package retains the identical tested DLLs. Behaviour on other game or loader versions may vary.

Bring your own music into the turret. Reimagined builds on [Custom Records by svr2kos2](https://www.nexusmods.com/ironnest/mods/15) and lets you decide when to load your vinyl collection.

By default, the mod skips music imports during startup and menu transitions. Once you’re in a mission, look at the record stand and press **F8**. Your tracks appear as vinyl records you can pick up and play. Import once per game session; subsequent missions automatically retain or restore previously imported records.

Want another song halfway through a mission? Copy it into the music folder and press **F8** again. Only new tracks are imported. To remove a song, move its file out of the folder and use **Shift + F8** to rebuild. You can do both without restarting the game.

## Two ways to load your collection

| Keys | What happens |
| --- | --- |
| **F8** | Add new tracks. Keep the existing records where you put them. Retry files that previously failed to load. |
| **Shift + F8** | Clear the custom records and session audio cache, then recreate them from the current folder. Use after removing, renaming or editing tracks. |
| **F9** | Write a report to `MelonLoader/Latest.log` with imported/live/missing counts, decode and cache-hit counters, restored discs, estimated PCM memory, and each disc's parent/local/world coordinates. |

On laptops you may need to hold **Fn** as well. Stop playback and put down any custom record before a full rebuild.

## Installation

1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader.Installer/releases/latest) for the Windows game. Launch once, then close the game.
2. For a fresh installation, download the v1.0.0 base installer and extract it beside the game executable. This installs the audio libraries and default configuration.
3. In Steam, right-click IRON NEST and choose **Manage → Browse local files**.
4. Download the v1.2.2 update. Copy its `Mods/IronNestFCS.CustomRecords.dll` and `UserLibs/NestRecords.Controls.dll` into the matching folders, replacing both old DLLs together. Do not copy the `Source` folder into the game.
5. Start the game through Steam. Check the MelonLoader log for version **1.2.2**.

**Upgrading from Custom Records or a test build?** Back up the existing mod and helper DLLs outside the game directory. Replace `Mods/IronNestFCS.CustomRecords.dll` and `UserLibs/NestRecords.Controls.dll` together. Keep your existing music and preferred `NestRecords.ini`. Use only one version at a time. Check before replacing shared libraries used by other mods.

## Your first record

1. Put a local MP3, WAV or FLAC file directly inside `UserData/CustomRecords`.
2. Include embedded artwork or a matching JPG, JPEG or PNG alongside the audio. For example, use `My Song.mp3` and `My Song.jpg`. Tracks without artwork are skipped.
3. Enter a mission and look at the original records. Press **F8** with the game in focus. Wait for the import to finish, then pick up your vinyl.

**A brief pause is expected.** The game can stop responding while it decodes audio. Longer tracks and larger batches take more time. Adding a few tracks at once shortens each pause. A rebuild processes every eligible file again.

## How scanning works

- F8 scans on demand. Copying a file alone does not start an import.
- The first scan of the session loads eligible songs. Subsequent scans skip successfully imported live records, ignoring letter case. Replacing the contents of an existing file requires a rebuild.
- Normal scene changes no longer clear the session cache. Missing physical records are automatically restored in an active mission, reusing decoded PCM, artwork and surviving audio clips. New discs are cloned under the native record Drag Surface so they move with the turret rather than remaining at old world coordinates.
- Adding artwork to a previously skipped track only requires another F8 scan.

## Settings and troubleshooting

The defaults in `UserData/NestRecords.ini` are a good starting point. Leave `DelaySeconds=-1` for manual loading. A value from 0 to 300 enables an initial delayed import during an active mission. Automatic restoration after the first import does not require enabling this option.

`FirstOffset` and `Spacing` control horizontal placement. `Lift` and `Rise` control height. Values are in Unity units relative to the chosen original vinyl. Use Shift + F8 after editing placement. Different records can overlap or land out of reach.

If a disc is missing, face the original records and press F9. Look for `[NestRecords]` and `[CustomRecords]` in `MelonLoader/Latest.log`. Check for missing artwork, skipped files and the tracked total. If a tracked record is inaccessible, put down any custom record and rebuild while looking at the stand.

When reporting an issue, include your mission, MelonLoader version, track count and relevant log lines. Remove account IDs and personal paths before sharing logs publicly.

## Uninstall

Close the game and remove the mod DLL, controls DLL and optional INI. Keep your music. Remove CSCore and TagLibSharp only if no other mod uses them. To roll back, restore your matching backup files.

[Credits and licences](CREDITS.md) · [Changes](CHANGELOG.md)

## Session memory

Decoded PCM remains in RAM until Shift+F8 or game exit. The first import still costs time and memory. Use F9 before and after moving to another mission: the decode count should stay unchanged for previously imported tracks. The live count should recover once the mission is active. Back up both DLLs before upgrading. No game assemblies are modified.

[Previous versions](downloads/) · [Historical 1.1.0 Test1 prerelease](https://github.com/IronNestPlayer/Iron-Nest-Record-Mod-Reimagined/releases/tag/v1.1.0-test1) · [Release history](https://github.com/IronNestPlayer/Iron-Nest-Record-Mod-Reimagined/releases)
