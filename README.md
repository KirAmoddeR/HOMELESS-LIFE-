# Homeless Life

Stardew Valley SMAPI mod project targeting the 1.6 generation.

## Version 0.4.2

- Start new saves on the Mountain near Linus's tent (default tile 31, 21; configurable).
- Redirect warps into Farm and FarmHouse back to the Mountain.
- Remove tools other than the hoe and scythe from the player's inventory.
- Re-check the tool restriction every 60 game ticks.
- Tap/interact with Clint inside the Blacksmith to open the quarry contract dialogue.
- Rent the quarry for 2,500g for seven in-game days.
- Purchase permanent quarry residence for 500,000g.
- Rental and permanent purchase state are saved per save file.
- Rental expiry is checked at save load and each new day.\n- After expiry, Clint offers a clear Pay / Leave renewal choice; returning later still allows renewal.\n- Expired renters are redirected out of the Quarry until they renew or purchase permanent residence.
- Enable the Harmony build reference required by the Clint interaction patch.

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

The rental/eviction contract and permanent-residence flag are implemented. A custom furnished shelter, bed, and dedicated sleep/respawn interaction are not yet implemented. Every carpenter/building route is not yet intercepted. NPC-specific hostile dialogue and planting/building outside the farm are not yet implemented.

## Build and compatibility

The project targets .NET 9 and compiles against the Android game and SMAPI reference assemblies supplied in `HomelessLife_BuildPrep.zip`.

GitHub Actions restores dependencies, compiles the DLL, and uploads the mod folder as a downloadable artifact.

Android Stardew Valley 1.6.15.3 compatibility still requires compilation against the matching Android SMAPI/game assemblies and an in-game test. The Android SMAPI port is experimental, and PC compilation alone would not prove Android compatibility.
