using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace HomelessLife;

internal sealed class ModEntry : Mod
{
    private ModConfig Config = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;

        helper.ConsoleCommands.Add(
            "homelesslife_status",
            "Shows the current Homeless Life mod status.",
            OnStatusCommand
        );

        Monitor.Log("Homeless Life 0.1.0 loaded. Gameplay features are not implemented yet.", LogLevel.Info);
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        Monitor.Log("Homeless Life is ready.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (Config.ShowLoadMessage)
            Monitor.Log("Homeless Life: save loaded.", LogLevel.Info);
    }

    private void OnStatusCommand(string command, string[] args)
    {
        Monitor.Log(
            "Homeless Life 0.1.0 — initial scaffold loaded; gameplay systems are planned for the next development stage.",
            LogLevel.Info
        );
    }
}
