# Homeless Life

Stardew Valley SMAPI mod project for Android-compatible Stardew Valley 1.6.15.3 / SMAPI 4.3.2.5.

## Version 0.8.4

### Implemented in source

- A player without an active Quarry rental or permanent residence is blocked from entering the Quarry; an uninitialized rental save no longer grants free access.

- New saves start on the Mountain near Linus's tent (default tile 31, 21; configurable).
- The hoe and scythe are retained by default. Copper pickaxe, axe, and watering can are purchasable through the Blacksmith counter only; purchased tools are retained. Other unapproved tools are removed.
- Quarry rental (2,500g for seven days) and permanent residence (500,000g) are offered through the Blacksmith counter interaction only.
- Rental expiry, eviction from the Quarry, and renewal handling are implemented.
- Robin's outdoor building-location picker supports Beach, Mountain, Forest, Quarry, and Town.
- Outdoor planting and hoe-digging patches cover selected outdoor maps.
- Entering Farm or FarmHouse before ownership is blocked; the player is returned to the Mountain near Linus's tent.
- A staged opening event automatically starts at the Mountain campsite when a new save begins. Linus approaches and speaks to the player; the follow-up choice offers to stay, decline, or answer rudely (the rude answer costs 90 friendship points).
- Clint offers a repeatable daily job: deliver 10 wood for 500g, once per in-game day.
- Homeless reputation improves by one point per day, up to 10; the chance of hostile villager dialogue gradually decreases.
- After farm ownership is flagged, villagers can react once, and Linus has a one-time follow-up line.
- Tool purchases, quarry rental, permanent quarry residence, and quarry status are accessed through the Blacksmith counter, not through Clint's NPC dialogue or console commands.

### Linus house — first location prototype

- Added a separate Content Patcher pack that registers a location named “Дом Линуса” and adds an entrance near the Mountain campsite.
- **Temporary limitation:** the location currently reuses the vanilla Seed Shop map. It is not yet the requested custom two-room house, has no original textures or furniture, and is not yet built through Robin. This is a functional location/warp foundation, not the finished house.
- Install the `[CP] Homeless Life House` folder alongside `HomelessLife` and install Content Patcher. Without Content Patcher, the location pack won't load.

### Important features still not complete

These are not falsely presented as finished:

- The opening Linus scene is staged, but the tent sleep/bed interaction and automatic overnight stay are not implemented.
- Farm purchase via a physical sale sign near Lewis's house is not implemented. The old direct Lewis-dialogue purchase was removed because it contradicted the requested sign-based purchase. As a result, normal play currently has no in-game way to set the farm-purchased flag.
- Farm purchase price (1,500,000g), the eight-heart sign unlock, and farm access unlock still need the sign/map integration.
- Linus's separate custom two-room house, its map/furniture assets, Robin construction entry, tent removal, NPC relocation, post-build cutscene, hug, and +4-heart reward are not implemented.
- Farm-development stages and custom story cutscenes are not implemented.
- Outdoor building/planting patches compile but need in-game testing on each target map; some maps may reject specific building footprints or crop tiles.

## Build and compatibility

The project targets .NET 9 and compiles against the Android game and SMAPI reference assemblies stored in `HomelessLife_BuildPrep.zip`.

GitHub Actions restores dependencies, compiles `HomelessLife.dll`, and uploads the installable mod folder as an artifact.

A successful CI compile confirms compilation against the supplied reference assemblies. It does not prove that every menu, map interaction, crop placement, building footprint, or NPC behavior works in the Android game. In-game testing on Stardew Valley 1.6.15.3 with SMAPI 4.3.2.5 is still required.

## Install

Extract the downloaded artifact so the game has this structure:

```
Mods/
  HomelessLife/
    HomelessLife.dll
    manifest.json
```
