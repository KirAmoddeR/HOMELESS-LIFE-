# Homeless Life

Stardew Valley SMAPI mod project for Android-compatible Stardew Valley 1.6.15.3 / SMAPI 4.3.2.5.

## Version 0.8.5 — house architecture correction

The intended house exterior is **not a new outdoor location**. Once built, it must replace Linus's tent at the tent's existing position on the vanilla Mountain map. The interior is a separate location, entered through the door in that exterior. The supplied 240×336 pixel-art house image is now included in the Content Patcher pack at `assets/LinusHouse.png`.

### Current implementation status

- The previous incorrect outdoor warp to a separate house location has been removed.
- The Content Patcher pack now registers only a placeholder interior location. It still temporarily reuses the vanilla Seed Shop map.
- The house image asset is included and the build workflow now packages the complete Content Patcher folder, not just its JSON files.
- The C# source still has a Robin menu prototype and prerequisite checks, but it does not yet implement the actual house purchase/construction transaction.
- The house image is not yet placed on the Mountain map. The tent is not yet conditionally removed, Linus is not yet relocated, and the interior is not yet the requested two-room layout.
- The hug cutscene and +4-heart reward are not implemented.

## Other features currently present in source

- New saves start on the Mountain near Linus's tent (default tile 31, 21; configurable).
- The hoe and scythe are retained by default. Copper pickaxe, axe, and watering can are purchasable through the Blacksmith counter only; purchased tools are retained. Other unapproved tools are removed.
- Quarry rental (2,500g for seven days) and permanent residence (500,000g) are offered through the Blacksmith counter interaction.
- Rental expiry, eviction from the Quarry, and renewal handling are implemented.
- Robin's outdoor building-location picker supports Beach, Mountain, Forest, Quarry, and Town.
- Outdoor planting and hoe-digging patches cover selected outdoor maps.
- Entering Farm or FarmHouse before ownership is blocked.
- A staged opening event at the Mountain campsite offers the player a choice to stay, decline, or answer rudely.
- Clint offers a repeatable daily job: deliver 10 wood for 500g.
- Homeless reputation improves over time and reduces hostile villager dialogue.

## Build and compatibility

The project targets .NET 9 and compiles against the Android game and SMAPI reference assemblies stored in `HomelessLife_BuildPrep.zip`.

A successful GitHub Actions compile confirms compilation against those reference assemblies. It does not prove in-game behavior. Testing on Stardew Valley 1.6.15.3 with SMAPI 4.3.2.5 is still required.

## Install

Extract the artifact so the game has both folders under `Mods/`:

```
Mods/
  HomelessLife/
    HomelessLife.dll
    manifest.json
  [CP] Homeless Life House/
    manifest.json
    content.json
    assets/
      LinusHouse.png
```

Content Patcher is required for the house content pack.
