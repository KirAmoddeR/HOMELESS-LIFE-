using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Tools;

namespace HomelessLife;

internal sealed class ModEntry : Mod
{
    private const string StartedKey = "homelesslife_started";
    private const string QuarryPermanentKey = "quarry_permanent";
    private const string QuarryExpiryKey = "quarry_rental_expiry";
    private const int QuarryRentalPrice = 2500;
    private const int QuarryPermanentPrice = 500000;
    private const int QuarryRentalDays = 7;

    private ModConfig Config = new();
    private bool _redirectingFarmWarp;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        helper.Events.Player.Warped += OnPlayerWarped;

        helper.ConsoleCommands.Add("homelesslife_status", "Shows Homeless Life status.", OnStatusCommand);
        helper.ConsoleCommands.Add("homelesslife_rent_quarry", "Rent the quarry for seven days (use while inside Clint's Blacksmith).", OnRentQuarryCommand);
        helper.ConsoleCommands.Add("homelesslife_buy_quarry_home", "Buy permanent quarry residence (use while inside Clint's Blacksmith).", OnBuyQuarryCommand);
        helper.ConsoleCommands.Add("homelesslife_quarry", "Shows quarry rental status.", OnQuarryStatusCommand);

        Monitor.Log("Homeless Life 0.3.0 loaded.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        EnforceToolRules();

        bool hasStarted = Helper.Data.ReadSaveData<bool>(StartedKey);
        if (Config.StartAtLinusTent && !hasStarted)
        {
            Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
            Helper.Data.WriteSaveData(StartedKey, true);
            Monitor.Log("New Homeless Life save: moved the player to the Mountain near Linus's tent.", LogLevel.Info);
        }

        UpdateQuarryRentalExpiry();

        if (Config.ShowLoadMessage)
            Game1.addHUDMessage(new HUDMessage("Homeless Life: ты начинаешь жизнь без фермы.", HUDMessage.newQuest_type));
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        UpdateQuarryRentalExpiry();
        EnforceToolRules();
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

    private bool IsAtClintShop()
    {
        return Game1.currentLocation?.NameOrUniqueName == "Blacksmith";
    }

    private void OnRentQuarryCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        if (!IsAtClintShop())
        {
            Game1.addHUDMessage(new HUDMessage("Для аренды нужно находиться внутри кузницы Клинта.", HUDMessage.error_type));
            return;
        }

        if (Helper.Data.ReadSaveData<bool>(QuarryPermanentKey))
        {
            Game1.addHUDMessage(new HUDMessage("Карьер уже принадлежит тебе навсегда.", HUDMessage.newQuest_type));
            return;
        }

        if (Game1.player.Money < QuarryRentalPrice)
        {
            Game1.addHUDMessage(new HUDMessage("Не хватает денег: аренда стоит 2 500 з.", HUDMessage.error_type));
            return;
        }

        int currentExpiry = Helper.Data.ReadSaveData<int>(QuarryExpiryKey);
        int newExpiry = Math.Max(currentExpiry, Game1.Date.TotalDays) + QuarryRentalDays;

        Game1.player.Money -= QuarryRentalPrice;
        Helper.Data.WriteSaveData(QuarryExpiryKey, newExpiry);
        Game1.addHUDMessage(new HUDMessage("Ты арендовал карьер на 7 дней за 2 500 з.", HUDMessage.newQuest_type));
        Monitor.Log($"Quarry rented until game day {newExpiry}.", LogLevel.Info);
    }

    private void OnBuyQuarryCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        if (!IsAtClintShop())
        {
            Game1.addHUDMessage(new HUDMessage("Постоянное проживание можно купить у Клинта в кузнице.", HUDMessage.error_type));
            return;
        }

        if (Helper.Data.ReadSaveData<bool>(QuarryPermanentKey))
        {
            Game1.addHUDMessage(new HUDMessage("Карьер уже принадлежит тебе навсегда.", HUDMessage.newQuest_type));
            return;
        }

        if (Game1.player.Money < QuarryPermanentPrice)
        {
            Game1.addHUDMessage(new HUDMessage("Не хватает денег: постоянное проживание стоит 500 000 з.", HUDMessage.error_type));
            return;
        }

        Game1.player.Money -= QuarryPermanentPrice;
        Helper.Data.WriteSaveData(QuarryPermanentKey, true);
        Helper.Data.WriteSaveData(QuarryExpiryKey, 0);
        Game1.addHUDMessage(new HUDMessage("Ты приобрёл постоянное право жить в карьере.", HUDMessage.newQuest_type));
        Monitor.Log("Permanent quarry residence purchased.", LogLevel.Info);
    }

    private void OnQuarryStatusCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
            return;

        if (Helper.Data.ReadSaveData<bool>(QuarryPermanentKey))
        {
            Monitor.Log("Quarry residence: permanent.", LogLevel.Info);
            return;
        }

        int expiry = Helper.Data.ReadSaveData<int>(QuarryExpiryKey);
        int daysLeft = Math.Max(0, expiry - Game1.Date.TotalDays);
        Monitor.Log(daysLeft > 0
            ? $"Quarry rental active. Days remaining: {daysLeft}."
            : "No active quarry rental.", LogLevel.Info);
    }

    private void UpdateQuarryRentalExpiry()
    {
        if (Helper.Data.ReadSaveData<bool>(QuarryPermanentKey))
            return;

        int expiry = Helper.Data.ReadSaveData<int>(QuarryExpiryKey);
        if (expiry > 0 && Game1.Date.TotalDays >= expiry)
        {
            Helper.Data.WriteSaveData(QuarryExpiryKey, 0);
            Game1.addHUDMessage(new HUDMessage("Срок аренды карьера закончился.", HUDMessage.error_type));
            Monitor.Log("Quarry rental expired.", LogLevel.Info);
        }
    }

    private void OnStatusCommand(string command, string[] args)
    {
        int expiry = Helper.Data.ReadSaveData<int>(QuarryExpiryKey);
        bool permanent = Helper.Data.ReadSaveData<bool>(QuarryPermanentKey);
        string quarry = permanent ? "permanent" : expiry > Game1.Date.TotalDays ? $"rented until day {expiry}" : "not rented";

        Monitor.Log(
            $"Homeless Life 0.3.0 — farm access restriction and tool rules enabled; quarry: {quarry}.",
            LogLevel.Info
        );
    }
}
