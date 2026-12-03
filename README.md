# Homeless Life

Stardew Valley SMAPI mod project targeting the 1.6 generation.

## Version 0.4.1

- Start new saves on the Mountain near Linus's tent (default tile 31, 21; configurable).
- Redirect warps into Farm and FarmHouse back to the Mountain.
- Remove tools other than the hoe and scythe from the player's inventory.
- Re-check the tool restriction every 60 game ticks.
- Tap/interact with Clint inside the Blacksmith to open the quarry contract dialogue.
- Rent the quarry for 2,500g for seven in-game days.
- Purchase permanent quarry residence for 500,000g.
- Rental and permanent purchase state are saved per save file.
- Rental expiry is checked at save load and each new day.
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

The contract and ownership flag are implemented, but the quarry does not yet have a custom furnished shelter, bed, or dedicated sleep/respawn interaction. The normal farm and farmhouse entrances are blocked, but every carpenter/building route is not yet intercepted. NPC-specific hostile dialogue is not implemented.

## Build and compatibility

The project targets .NET 6 and uses Pathoschild.Stardew.ModBuildConfig 4.4.0. The build requires a local Stardew Valley installation because the game and SMAPI assemblies are not distributed through the project.

For GitHub Actions compilation, configure the repository Actions variable `STARDEW_VALLEY_GAME_PATH` to a game installation directory accessible to the runner. The workflow then compiles the mod and uploads a build artifact. Without that variable, it only validates project metadata and restores NuGet dependencies.

Android Stardew Valley 1.6.15.3 compatibility still requires compilation against the matching Android SMAPI/game assemblies and an in-game test. The Android SMAPI port is experimental, and PC compilation alone would not prove Android compatibility.
