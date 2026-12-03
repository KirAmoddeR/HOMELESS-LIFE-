# Homeless Life

A Stardew Valley SMAPI mod project for the 1.6 generation.

## Implemented in 0.2.0

- On the first load of a save, move the player to the Mountain near Linus's tent.
- Redirect attempts to enter the Farm or FarmHouse back to the Mountain.
- Remove tools other than the hoe and scythe from the player's inventory.
- Re-check the tool restriction periodically, so newly acquired tools are removed too.
- Provide a `homelesslife_status` SMAPI console command.

## Configuration

SMAPI creates `config.json` after the mod is loaded. The default options are:

- `StartAtLinusTent`: start a save near Linus's tent.
- `BlockFarmAccess`: redirect the player away from the farm and farmhouse.
- `SpawnTileX` / `SpawnTileY`: Mountain map tile used for the starting point and farm redirect.

If the spawn tile is blocked on your map, adjust the coordinates in config.json.

## Planned next systems

- Prevent normal house construction and ownership.
- Add Clint's temporary quarry rental (2,500g for 7 days) and permanent quarry residence (500,000g).
- Add NPC reactions and homeless dialogue.
- Add survival progression and alternate places to live.

## Compatibility

The project targets .NET 6 and the Stardew Valley 1.6 SMAPI API. Android compatibility with Stardew Valley 1.6.15.3 must be verified in the matching Android SMAPI environment. The source has not yet been confirmed by an Android in-game test.
