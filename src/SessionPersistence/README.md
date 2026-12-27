# IRON NEST Record Mod - Reimagined 1.2.2
## Parent-aware record persistence | MelonLoader 0.7.5
The 1.2.1 live test showed 12/12 records surviving a tutorial mission transition and a constant 12 decodes. The old importer detached clones from their parent, leaving them in world space when the turret changed position.

This release uses exactly the two DLLs from the successful 1.2.2 Test 1. It clones each record as a sibling under its original native Drag Surface before Awake/OnEnable and removes the legacy SetParent(null, true) step. It retains the 1.2.1 audio/cache/restore logic. F9 now reports each record's parent, local position, and world position. If the template lacks a native DragSurface parent, it logs a warning and falls back to the original root placement.

## Install and test
1. Exit the game. Back up the old matching mod and controls DLLs outside the game directory.
2. Copy BOTH included DLLs into their matching game directories: Mods/IronNestFCS.CustomRecords.dll and UserLibs/NestRecords.Controls.dll. Keep existing CSCore, TagLibSharp, NestRecords.ini, CustomRecords music and Budget Cuts.
3. Start an active mission; F8 once, then F9. Look for "Created record under native Drag Surface" and parent=Drag Surface in the report.
4. Put down any playing/held record, change missions, then F9 without importing. Compare the parent, local coordinates and decode count. Check that the records stay accessible and play normally.
5. If the test fails, stop the game, restore both earlier DLLs, and share the relevant MelonLoader log.

F8 adds new/missing files; Shift+F8 intentionally clears/rebuilds; F9 reports.
Decoded audio stays available through the session, consuming RAM until rebuild or exit.

Compiled successfully, passed static IL and synthetic cached-PCM checks, and the local player confirmed that record placement and mission persistence work in the game. Other game or loader versions have not been exhaustively tested. New installation requires the base 1.0.0 package audio dependencies. No original game files are included or altered.

Source contains the hash-pinned offline Test2 patcher and helper, requiring local MelonLoader/interops and .NET 6 SDK.
## SHA-256
IronNestFCS.CustomRecords.dll: C6953D3EB1515446CC52CD9FAD886D3FB3FD7E66FE51D72290D002EE9AD088FD
NestRecords.Controls.dll: 60D5150E48554E41A1DF3408CFDB42C6F51586DE8725E9B849AB32BF39625474

