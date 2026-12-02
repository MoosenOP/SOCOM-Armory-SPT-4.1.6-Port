# SOCOM Armory — Unofficial SPT 4.1.6 Port

This repository is for the **SPT 4.1.6 compatibility port** of [SOCOM Armory](https://sp-mod.com/mod/1835/socom-armory-new-quests-story-line), originally created by **MT_Militia**.

All original creative credit belongs to MT_Militia. The original author explicitly granted permission for this unofficial port to be published on the Forge. This is not an official update by the original author.

## Scope of changes

- Updated compatibility with SPT 4.1.6 server APIs.
- Changed `"unlockedByDefault": false` to `true` to avoid potential starting quest lockouts with different profiles.

### Forge 3.0.5 (internal assembly 2.0.4) — Progression and quest zone fixes

- Corrected SOCOM LL2/LL3/LL4 reputation requirements to 0.09/0.15/0.24 so profiles starting at zero standing can reach all loyalty levels with the existing eight quests.
- Register custom quest placement zones through WTT CommonLib, including the Deniable Signal jammer zone on Customs.
- Preserve original zone coordinates, rotation, dimensions, quest IDs, quest rewards, item IDs, level and spending requirements, and trader availability.
- Existing profiles should not require a wipe. Back up profiles before updating.

The previous Forge 3.0.4 release used internal assembly version 2.0.3. Forge 3.0.5 retains the compatible 2.0.x assembly version series for existing SOCOM expansion dependencies.

The 3.0.5 source changes (assembly 2.0.4) are prepared; the player archive requires a new build against SPT 4.1.6 and compatible WTT CommonLib references. In-game placement has not been verified.

## Installation

Download the **player release archive** from the Forge, not this source repository. Extract into the directory containing `SPT_Runtime`, resulting in `SPT_Runtime/user/mods/SOCOM/`. Install the dependencies listed on the Forge page.

## Source status

The C# source, project file, and original `Resources` tree (JSON data, quest images, and Unity bundles) are published in this repository. The tested player release is distributed separately.

## Source and building

The source project targets SPT 4.1.6 and requires the matching SPT development assemblies and WTT CommonLib references. See [`BUILDING.md`](BUILDING.md) and `SOCOM.csproj` for build guidance. Third-party reference DLLs are intentionally not distributed here.

**Note:** The correspondence between the published source and the tested compiled DLL has not yet been independently verified by a reproducible build.

## License and attribution

The original mod's applicable license and third-party asset permissions should be reviewed against the [original project](https://sp-mod.com/mod/1835/socom-armory-new-quests-story-line). No separate license is asserted for the original creator's work here. The unrelated SPT server project license is not included as a SOCOM license.
