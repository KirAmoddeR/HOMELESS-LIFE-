# Homeless Life

Stardew Valley SMAPI mod project targeting the 1.6 generation.

## Version 0.4.0

- Start new saves on the Mountain near Linus's tent (default tile 31, 21; configurable).
- Redirect warps into Farm and FarmHouse back to the Mountain.
- Remove tools other than the hoe and scythe from the player's inventory.
- Re-check the tool restriction every 60 game ticks.
- Tap/interact with Clint inside the Blacksmith to open the quarry contract dialogue.
- Rent the quarry for 2,500g for seven in-game days.
- Purchase permanent quarry residence for 500,000g.
- Rental and permanent purchase state are saved per save file.
- Rental expiry is checked at save load and each new day.

## Clint's quarry dialogue

Inside the Blacksmith, interact with Clint using the normal touch/tap control. The dialogue offers:
- Rent quarry — 2,500g / 7 days.
- Permanent residence — 500,000g.
- Check current contract status.
- Leave without buying.

The console commands remain available as fallback:
- `homelesslife_rent_quarry`
- `homelesslife_buy_quarry_home`
- `homelesslife_quarry`
- `homelesslife_status`

## Important limitations

The contract and ownership flag are implemented, but the quarry does not yet have a custom furnished shelter, bed, or dedicated sleep/respawn interaction. The normal farm and farmhouse entrances are blocked, but every carpenter/building route is not yet intercepted. NPC-specific hostile dialogue is not implemented.

## Compatibility and testing

Targets .NET 6 and SMAPI 4.x for Stardew Valley 1.6. Android compatibility with Stardew Valley 1.6.15.3 still needs compilation against the matching Android SMAPI/game assemblies and in-game testing. GitHub Actions validates project metadata and skips compilation when the game installation is unavailable on the runner.
