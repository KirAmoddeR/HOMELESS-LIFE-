# Homeless Life

Stardew Valley SMAPI mod project targeting the Android-compatible Stardew Valley 1.6.15 / SMAPI 4.3.2 API surface.

## Version 0.6.0

### Implemented in source

- New saves can start on the Mountain near Linus's tent (default tile 31, 21; configurable).
- The player starts with the hoe and scythe; other tools are removed.
- Hostile villager dialogue can occur randomly.
- Quarry contract data is saved per save: rent for 2,500g / 7 days or buy permanent residence for 500,000g.
- Quarry rental expiry and eviction handling are implemented.
- Outdoor planting and hoe-digging patches cover selected outdoor maps.
- Robin's outdoor building-location picker is implemented for selected maps.
- Entering Farm or FarmHouse before farm ownership now shows the requested private-property warning and does not teleport the player away.
- Clint's ordinary dialogue is allowed to display before the current quarry contract menu is offered.

### Not yet implemented

The following features are specified for the next development stage and are not included in the 0.6.0 DLL yet:

- Linus's branching introductory cutscene, the two response paths, friendship penalty/reward, hug animation, and overnight invitation.
- Linus's tent sleep/bed interaction.
- A real counter/tile interaction in the Blacksmith for quarry rental and tool purchases. The current quarry menu is still queued after interacting with Clint; it is not yet moved to the counter.
- Direct purchase of copper tools at the Blacksmith counter (pickaxe 20,000g, axe 15,000g, watering can 25,000g).
- Lewis's farm-sale sign appearing at 8 hearts and farm purchase for 1,500,000g.
- Reputation progression, paid odd jobs, expanded Linus dialogue, farm-development progression, villager reactions to farm purchase, and Linus's memories.
- Robin's separate one-storey, two-room Linus house (bedroom plus living room/kitchen), its construction flow, replacement of the tent, and the post-construction cutscene with the two answers, +4 hearts, and hug.
- A bespoke indoor house map, furnished bedroom/living room/kitchen, and reliable NPC relocation require custom game assets and event/map integration; these must not be represented as complete until packaged and tested.

## Build and compatibility

The project targets .NET 9 and compiles against the Android game and SMAPI reference assemblies supplied in `HomelessLife_BuildPrep.zip`.

GitHub Actions restores dependencies, compiles the DLL, and uploads the mod folder as an artifact.

A successful CI compile confirms source compilation against the supplied reference assemblies; it does not prove that events, map edits, menus, or NPC animations work in the Android game. Android in-game testing on Stardew Valley 1.6.15.3 with SMAPI 4.3.2.5 is still required.

## Install

Extract the artifact so the game has this structure:

```
Mods/
  HomelessLife/
    HomelessLife.dll
    manifest.json
```
