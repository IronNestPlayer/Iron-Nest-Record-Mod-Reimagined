# Changelog

## 1.2.2 — Records stay with the turret

This release fixes an issue found in v1.2.1: imported records survived mission transitions, but their GameObjects were detached from the original record surface and could end up outside the accessible part of the turret.

- New discs are instantiated under the original native Drag Surface rather than detached in world space.
- The session audio cache and automatic restoration logic remain unchanged: import once, retain the decoded audio between missions.
- F9 additionally reports each record's parent plus its local and world coordinates, making placement issues easier to diagnose.
- No extra MP3 decoding for successful retained tracks. Decoded audio remains in RAM until Shift+F8 or game exit.
- The local player confirmed the v1.2.2 Test 1 fix works in-game. Both DLLs are byte-identical to that tested build; only the public ZIP's documentation and licensing notices have been refreshed. Compiled and checked against local MelonLoader 0.7.5 / game interop assemblies. Other versions are not exhaustively tested.

### Install

Close the game. Back up and replace **both** `Mods/IronNestFCS.CustomRecords.dll` and `UserLibs/NestRecords.Controls.dll` together. Keep existing custom music, INI and audio libraries. For a clean installation, install the [v1.0.0 base package](https://github.com/IronNestPlayer/Iron-Nest-Record-Mod-Reimagined/releases/tag/v1.0.0) first for dependencies, then apply this two-DLL update.

F8 imports new/missing records; Shift+F8 rebuilds; F9 reports. Original game files and Budget Cuts are unaffected. Includes patch source, license and credits.

SHA-256: `29e8a2b562030992e6a19fb3c522bbcfabd68ef32eb38806594527279a57912c`

## 1.2.1 — Session Persistence

The publication revision of v1.2.0, with internal mod version 1.2.1 and refreshed package documentation. No additional gameplay changes.

- Import once per game session. Missing discs restore automatically when an active mission becomes ready.
- Previously decoded music is reused without another MP3 decode. Cached PCM occupies RAM until rebuild or exit.
- F8 imports new or missing tracks; Shift+F8 clears and rebuilds; F9 reports cached PCM, decodes and restored discs.
- Built for MelonLoader 0.7.5; compiled and patched against the installed game assemblies. Cache smoke test passed. Live mission-transition playback still requires testing.

**Install:** Close IRON NEST. Back up and replace BOTH `Mods/IronNestFCS.CustomRecords.dll` and `UserLibs/NestRecords.Controls.dll`. Keep existing music, INI, CSCore and TagLibSharp. For a fresh installation, install the v1.0.0 base ZIP first and then replace the two DLLs with this update. The ZIP includes patch source. Budget Cuts and original game assemblies are unaffected.

## 1.2.0 — Session Persistence (initial build)

- First session-persistence build: normal scene changes no longer destroy the custom-record collection.
- Retain decoded PCM, cover artwork and surviving clips across missions; restore missing physical discs automatically.
- F8 adds new or missing tracks; Shift+F8 intentionally clears and rebuilds the cache; F9 reports live/missing counts and decode/cache counters.
- Built against MelonLoader 0.7.5 and the local Incremental Records Test2 layout. Isolated PCM cache and assembly checks passed; live mission transition playback is not verified.

**Installation:** Two-DLL upgrade; replace both matching DLLs. Fresh installations need the original v1.0.0 base release's audio dependencies and config. Keep your own songs and settings. Close the game before upgrading. This initial build is archived; use v1.2.2 for current downloads.

## 1.1.0 Test 1 — historical compatibility test

This is the original archived Test 1 ZIP, unchanged. Its documentation describes the original private compatibility test; it is being made available publicly for historical reference, not as a recommended or verified stable build. It predates session persistence.

- Runtime version diagnostics and game record member probing.
- Support for field/property record-audio assignment; improved template selection and bounded searches.
- Managed lifecycle exception guards and incomplete-clone cleanup where possible.
- Adjustable per-track and per-collection decoded PCM limits.
- Preserved F8 incremental import, Shift+F8 rebuild and F9 diagnostics.

The original package passed simulated logic and binding tests. It was not verified in the live game with MelonLoader 0.7.5 at the time; native and loader-level crashes remain possible. This build still resets records on scene changes.

**Use v1.2.2 for the current session-persistence update.** If testing an older version, close the game and back up both mod DLLs outside the game folder. Do not install multiple copies or overwrite shared dependencies unnecessarily. The ZIP contains its original documentation and licensing notices.

SHA-256: `fd9a7130000c8c28dab0effd7104a289d0182a783c9baa0fd5bccbf73d958a42`

## 1.0.0 — First public release of Reimagined

Based on Custom Records 1.0.3 by svr2kos2. Reimagined has its own version numbering.

- Manual loading by default to avoid decoding the collection during startup.
- F8 adds new records and retries unsuccessful imports in the current scene.
- Shift + F8 rebuilds the collection after edits or removals.
- F9 reports tracked records and their locations in the MelonLoader log.
- Adjustable placement without the old five-position cap.
- Optional delayed loading and bundled audio dependencies.

### Compatibility

The Test 2 gameplay code was tested in Calibration Fire with eight custom MP3s on Windows 11 and MelonLoader 0.7.4. The release changes identification and packaging. The release DLLs passed simulated checks. In-game behaviour on other configurations may vary.
