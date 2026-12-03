# Homeless Life

Stardew Valley SMAPI mod project targeting the 1.6 generation.

## Version 0.3.0 source features

- First-load spawn on the Mountain map near Linus's tent (default tile 31, 21; configurable).
- Redirects warps into Farm and FarmHouse back to the Mountain.
- Removes tools other than the hoe and scythe from the inventory.
- Re-checks the tool restriction every 60 game ticks.
- Saves quarry rental and permanent-residence state per save.
- Quarry rental: 2,500g for seven in-game days.
- Permanent quarry residence: 500,000g.
- Rental expiry is checked at save load and each new day.

## Quarry commands (temporary interface)

The purchase commands currently require the player to be inside the Blacksmith location:
- `homelesslife_rent_quarry` — pay 2,500g and rent for seven days.
- `homelesslife_buy_quarry_home` — pay 500,000g for permanent quarry residence.
- `homelesslife_quarry` — print rental status.
- `homelesslife_status` — print overall mod status.

These are SMAPI console commands, not yet a custom dialogue/shop interaction with Clint. Use the SMAPI console to run them while inside the Blacksmith.

## Not implemented yet

- A custom Clint dialogue and purchase menu.
- Physical shelter/bed placement and a safe quarry sleeping/respawn point.
- Full prevention of farmhouse construction/Carpenter purchases (the current code blocks entering Farm/FarmHouse, but does not yet intercept every construction route).
- NPC-specific hostile dialogue/reactions.

## Compatibility and testing

Targets .NET 6 and SMAPI 4.x for Stardew Valley 1.6. Android compatibility with Stardew Valley 1.6.15.3 has not yet been confirmed by compiling against the Android game assemblies and testing in-game. The GitHub Actions workflow validates project metadata; it skips compilation when the game installation isn't available on the runner.
