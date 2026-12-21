# Credits and redistribution

**Original mod** · [Custom Records v1.0.3 by svr2kos2](https://www.nexusmods.com/ironnest/mods/15) · [upstream project](https://github.com/svr2kos2/IronNestFCS/tree/master/IronNestFCS.CustomRecords)

Reimagined is an unofficial modification of the original record creation, artwork and playback code. It changes import timing, track selection and placement, and adds keyboard controls and diagnostics. The original MIT notice is preserved in [LICENSE](LICENSE). The Reimagined changes are distributed under the same MIT terms. Third-party libraries retain their own licences.

- [CSCore 1.2.1.2](https://www.nuget.org/packages/CSCore/1.2.1.2) by Florian R. supplies audio decoding. The player package includes the unmodified net35-client DLL under the [Microsoft Public License](licenses/CSCore.md).
- [TagLibSharp 2.3.0](https://www.nuget.org/packages/TagLibSharp/2.3.0) reads tags and cover art. Copyright (c) 2006–2007 Brian Nickel and (c) 2009–2020 other contributors. The unmodified netstandard2.0 library is distributed under [LGPL 2.1 only](licenses/TagLibSharp.txt). The [library source and build files](licenses/TagLibSharp-2.3.0-source.zip) come from [TaglibSharp-2.3.0.0](https://github.com/mono/taglib-sharp/tree/TaglibSharp-2.3.0.0). Extract and build the project in src/TaglibSharp for netstandard2.0. Users may modify or replace the separate library and reverse engineer for debugging those modifications.
- [Mono.Cecil](https://github.com/jbevain/cecil) is used only by the build tool. [MelonLoader](https://github.com/LavaGang/MelonLoader) is installed separately.

No music, cover art or game assets are included. Keep the licence notices and corresponding library source with copies of the release. This community project is unaffiliated with the game's developers.
