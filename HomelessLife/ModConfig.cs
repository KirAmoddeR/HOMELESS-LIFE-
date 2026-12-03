namespace HomelessLife;

internal sealed class ModConfig
{
    public bool ShowLoadMessage { get; set; } = true;
    public bool StartAtLinusTent { get; set; } = true;
    public bool BlockFarmAccess { get; set; } = true;
    public int SpawnTileX { get; set; } = 31;
    public int SpawnTileY { get; set; } = 21;
}
