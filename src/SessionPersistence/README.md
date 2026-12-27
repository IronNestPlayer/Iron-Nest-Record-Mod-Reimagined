# IRON NEST Record Mod - Reimagined 1.2.1
## Session Persistence | MelonLoader 0.7.5
Built against local IRON NEST IL2CPP assemblies and Incremental Records Test2. This is a two-DLL upgrade; fresh installs need CSCore and TagLibSharp from the existing v1.0.0 release. Version 1.2.1 is the publication revision of 1.2.0, with matching internal version metadata.

## Install
1. Exit IRON NEST.
2. Back up your current Mods/IronNestFCS.CustomRecords.dll and UserLibs/NestRecords.Controls.dll outside the game directory.
3. Copy BOTH included DLLs into their matching folders in the game directory. Replace the two old DLLs.
4. Keep Budget Cuts, CSCore, TagLibSharp, NestRecords.ini, and your CustomRecords folder as they are. Do not copy Source into the game.
5. Start a mission and press F8 once. Wait for the import to finish.

## Controls
- F8: Add new or missing records, without duplicating already loaded ones.
- Shift+F8: Intentionally clear the full session cache, then rebuild.
- F9: Log imported/live/missing counts, PCM MiB, number of decodes, cache hits and restored discs.

During real scene changes the mod no longer explicitly destroys its custom records. It retains existing physical discs where the game retains the template scene, and automatically restores missing discs once an active mission is ready. Decoded PCM, cover artwork, and native audio clips are retained or reused while possible. No repeat MP3 decoding for a successfully cached track during that session. The session cache ends when the game closes. First import still takes time. Retaining the decoded PCM uses memory between missions; no extra full managed PCM copies are intended. F9 reports the PCM footprint.

## Verification and limitations
Both components compiled or were patched offline and checked for compatible assembly references, helper method signatures and scene cleanup branch behavior. A standalone C# test confirmed one decode and identical PCM reference, channels and sample rate on repeat access. No live game launch or mission-transition playback test has been performed. Test F9 before and after entering another mission: decode count should stay unchanged for previously imported tracks, and live count should recover if the game removed records. If the update fails, exit and replace both DLLs with your backups.

## Source
Source includes the new controls and an offline Mono.Cecil patcher for the exact existing Test2 DLL. Patcher refuses any different input hash. Local .NET 6 SDK and installed MelonLoader / IL2CPP assemblies required. The Patcher project uses Mono.Cecil from the local MelonLoader installation. Do not patch the game assemblies.
## SHA-256
IronNestFCS.CustomRecords.dll: D4A805E09D16CFDB87B03D32DE3D9C85329860096A3F31EAE8EE465AD751E71A
NestRecords.Controls.dll: DA1875CAF67F27A8D6BA582E63F48025A02EA8887D61BBD8CEDBC745BD3EB104
