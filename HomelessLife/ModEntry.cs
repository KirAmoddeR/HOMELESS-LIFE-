using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Tools;

namespace HomelessLife;

internal sealed class ModEntry : Mod
{
    private ModConfig Config = new();
    private bool _redirectingFarmWarp;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        helper.Events.Player.Warped += OnPlayerWarped;

        helper.ConsoleCommands.Add(
            "homelesslife_status",
            "Shows the current Homeless Life mod status.",
            OnStatusCommand
        );

        Monitor.Log("Homeless Life 0.2.0 loaded.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        EnforceToolRules();

        bool hasStarted = Helper.Data.ReadSaveData<bool>("homelesslife_started");
        if (Config.StartAtLinusTent && !hasStarted)
        {
            Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
            Helper.Data.WriteSaveData("homelesslife_started", true);
            Monitor.Log("New Homeless Life save: moved the player to the Mountain near Linus's tent.", LogLevel.Info);
        }

        if (Config.ShowLoadMessage)
            Game1.addHUDMessage(new HUDMessage("Homeless Life: вы начинаете жизнь без фермы.", HUDMessage.newQuest_type));
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer || !e.IsMultipleOf(60))
            return;

        EnforceToolRules();
    }

    private void OnPlayerWarped(object? sender, WarpedEventArgs e)
    {
        if (!Config.BlockFarmAccess || !e.IsLocalPlayer || _redirectingFarmWarp)
            return;

        string destination = e.NewLocation.NameOrUniqueName;
        if (destination != "Farm" && destination != "FarmHouse")
            return;

        _redirectingFarmWarp = true;
        try
        {
            Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
            Game1.addHUDMessage(new HUDMessage("Ты больше не живёшь на ферме.", HUDMessage.error_type));
        }
        finally
        {
            _redirectingFarmWarp = false;
        }
    }

    private void EnforceToolRules()
    {
        Farmer player = Game1.player;
        for (int i = player.Items.Count - 1; i >= 0; i--)
        {
            Item? item = player.Items[i];
            if (item is not Tool)
                continue;

            bool allowed = item is Hoe || (item is MeleeWeapon weapon && weapon.isScythe());
            if (!allowed)
            {
                player.Items[i] = null;
                Monitor.Log($"Removed unavailable tool: {item.DisplayName}.", LogLevel.Trace);
            }
        }
    }

    private void OnStatusCommand(string command, string[] args)
    {
        Monitor.Log(
            "Homeless Life 0.2.0 — start near Linus's tent, restrict farm access, and keep only the hoe and scythe.",
            LogLevel.Info
        );
    }
}
