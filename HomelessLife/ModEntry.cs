using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Tools;

namespace HomelessLife;

internal sealed class ModEntry : Mod
{
    private const string StartedKey = "homelesslife_started";
    private const string LinusIntroKey = "linus_intro_seen";
    private const string LinusOfferAcceptedKey = "linus_offer_accepted";
    private const string LinusFirstNightKey = "linus_first_night_seen";
    private const string FarmPurchasedKey = "farm_purchased";
    private const string OddJobDayKey = "odd_job_day";
    private const string OddJobCompletedKey = "odd_job_completed";
    private const string ReputationKey = "homeless_reputation";
    private const string LinusFarmThanksKey = "linus_farm_thanks";
    private const int FarmPrice = 1500000;
    private const string QuarryPermanentKey = "quarry_permanent";
    private const string QuarryExpiryKey = "quarry_rental_expiry";
    private const string QuarryExpiryNoticeKey = "quarry_expiry_notice";
    private const int QuarryRentalPrice = 2500;
    private const int QuarryPermanentPrice = 500000;
    private const int QuarryRentalDays = 7;


    private const string CopperPickaxeKey = "tool_copper_pickaxe";
    private const string CopperAxeKey = "tool_copper_axe";
    private const string CopperWateringCanKey = "tool_copper_watering_can";

    private static ModEntry? Instance;
    private ModConfig Config = new();
    private bool _redirectingFarmWarp;
    private Event? _activeLinusIntroEvent;
    private Event? _activeLinusNightEvent;

    public override void Entry(IModHelper helper)
    {
        Instance = this;
        Config = helper.ReadConfig<ModConfig>();

        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        helper.Events.Player.Warped += OnPlayerWarped;

        var harmony = new Harmony(ModManifest.UniqueID);
        harmony.Patch(
            original: AccessTools.Method(typeof(NPC), nameof(NPC.checkAction)),
            prefix: new HarmonyMethod(typeof(ModEntry), nameof(ClintCheckActionPrefix))
        );
        harmony.Patch(
            original: AccessTools.Method(typeof(GameLocation), "performAction"),
            prefix: new HarmonyMethod(typeof(ModEntry), nameof(BlacksmithCounterActionPrefix))
        );
        harmony.Patch(
            original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.CheckItemPlantRules),
                new[] { typeof(string), typeof(bool), typeof(bool), typeof(string).MakeByRefType() }),
            postfix: new HarmonyMethod(typeof(ModEntry), nameof(AllowOutdoorPlantingPostfix))
        );
        harmony.Patch(
            original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.doesTileHaveProperty),
                new[] { typeof(int), typeof(int), typeof(string), typeof(string), typeof(bool) }),
            postfix: new HarmonyMethod(typeof(ModEntry), nameof(MakeOutdoorTilesDiggablePostfix))
        );

        helper.ConsoleCommands.Add("homelesslife_status", "Shows Homeless Life status.", OnStatusCommand);

        Monitor.Log("Homeless Life 0.8.2 loaded.", LogLevel.Info);
    }

    private static bool BlacksmithCounterActionPrefix(object[] __args)
    {
        if (Instance is null || !Context.IsMainPlayer || !Context.IsWorldReady)
            return true;

        string[]? action = __args.OfType<string[]>().FirstOrDefault();
        if (action is null || action.Length == 0)
            return true;

        if (action[0] == "HL_FarmSaleSign"
            && Game1.currentLocation?.NameOrUniqueName == "Town")
        {
            Instance.OpenFarmSaleSign();
            return false;
        }

        if (action.Length < 2 || action[0] != "Shop" || action[1] != "Blacksmith")
            return true;

        if (Game1.currentLocation?.NameOrUniqueName != "Blacksmith")
            return true;

        NPC? clint = Game1.getCharacterFromName("Clint");
        if (clint is null)
            return true;

        Instance.OpenClintQuarryMenu(clint);
        return false;
    }

    private static bool ClintCheckActionPrefix(NPC __instance, Farmer who, GameLocation l, ref bool __result)
    {
        if (Instance is null || !Context.IsMainPlayer)
            return true;

        if (who.ActiveObject != null || Game1.CurrentEvent != null || Game1.activeClickableMenu != null)
            return true;

        if (__instance.Name == "Robin" && l.NameOrUniqueName == "CarpenterShop")
        {
            Instance.OpenOutdoorBuildingMenu(__instance);
            __result = true;
            return false;
        }

        if (__instance.Name == "Linus" && !Instance.ReadBool(LinusIntroKey))
        {
            Instance.StartLinusIntroduction(__instance);
            __result = true;
            return false;
        }

        if (__instance.Name == "Linus" && Instance.ReadBool(FarmPurchasedKey)
            && !Instance.ReadBool(LinusFarmThanksKey))
        {
            Instance.WriteBool(LinusFarmThanksKey, true);
            Game1.drawObjectDialogue("Линус: Я слышал, что у тебя теперь есть собственная ферма. Я рад за тебя. Помни, что ты всегда можешь зайти ко мне. Я не забыл, как мы познакомились.");
            __result = true;
            return false;
        }

        if (Instance.ReadBool(FarmPurchasedKey) && Instance.TryShowFarmPurchaseReaction(__instance))
        {
            __result = true;
            return false;
        }

        double hostileChance = Math.Max(0.10, 0.35 - Instance.ReadInt(ReputationKey) * 0.025);
        if (Game1.random.NextDouble() >= hostileChance)
            return true;

        string[] hostileLines =
        {
            "Не стой рядом. Мне и без тебя хватает проблем.",
            "Тебе здесь не рады. Найди себе другое место.",
            "Опять ты? У меня нет для тебя ни времени, ни денег.",
            "Сначала найди нормальный дом, а потом разговаривай со мной.",
            "Не думай, что кто-то обязан тебе помогать."
        };
        string line = hostileLines[Game1.random.Next(hostileLines.Length)];
        __instance.CurrentDialogue.Push(new Dialogue(__instance, null, line));
        Game1.drawDialogue(__instance);
        __result = true;
        return false;
    }

    private void TryStartLinusIntroductionAtCamp()
    {
        if (!ReadBool(StartedKey) || ReadBool(LinusIntroKey)
            || _activeLinusIntroEvent is not null || Game1.eventUp
            || Game1.currentLocation?.NameOrUniqueName != "Mountain")
            return;

        NPC? linus = Game1.getCharacterFromName("Linus");
        if (linus is not null)
            StartLinusIntroduction(linus);
    }

    private void StartLinusIntroduction(NPC linus)
    {
        if (Game1.eventUp)
            return;

        // A real in-game event: the camera focuses on the Mountain campsite,
        // Linus approaches the player, and the first meeting is staged.
        string script =
            "none/31 21/farmer 30 21 2 Linus 32 21 0/" +
            "speak Linus \"Эй! Ты в порядке? Похоже, тебе негде жить.\"/" +
            "pause 500/" +
            "speak Linus \"Я знаю, каково это — остаться без дома. Здесь не роскошь, но можно укрыться от дождя.\"/" +
            "pause 500/" +
            "speak Linus \"Если хочешь, я покажу тебе, где можно переночевать.\"";

        Event intro = new Event(script, "HL_Linus_Intro", Game1.currentLocation.NameOrUniqueName);
        _activeLinusIntroEvent = intro;
        Game1.currentLocation.currentEvent = intro;
        Game1.currentLocation.startEvent(intro);
        Monitor.Log("Started the staged Linus introduction event.", LogLevel.Info);
    }

    private void FinishLinusIntroductionEvent()
    {
        if (_activeLinusIntroEvent is null || Game1.CurrentEvent is not null)
            return;

        _activeLinusIntroEvent = null;
        if (ReadBool(LinusIntroKey))
            return;

        NPC? linus = Game1.getCharacterFromName("Linus");
        if (linus is null)
            return;

        Game1.currentLocation.createQuestionDialogue(
            "Линус: Можешь остаться у моей палатки. Только, пожалуйста, не шуми ночью.",
            new[]
            {
                new Response("HL_Linus_Stay", "Спасибо. Я останусь."),
                new Response("HL_Linus_Decline", "Спасибо, но я справлюсь сам."),
                new Response("HL_Linus_Rude", "Отстань. Я тебя не просил.")
            },
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                WriteBool(LinusIntroKey, true);
                if (answer == "HL_Linus_Rude")
                {
                    farmer.changeFriendship(-90, linus);
                    Game1.drawObjectDialogue("Линус: Я просто хотел помочь... Ладно. Не буду навязываться.");
                }
                else if (answer == "HL_Linus_Stay")
                {
                    WriteBool(LinusOfferAcceptedKey, true);
                    Game1.drawObjectDialogue("Линус: Тогда устраивайся. Можешь переночевать в моей палатке.");
                }
                else
                {
                    Game1.drawObjectDialogue("Линус: Понимаю. Если передумаешь, я буду здесь.");
                }
            }),
            linus
        );
    }


    private void TryStartLinusFirstNightEvent()
    {
        if (!ReadBool(LinusOfferAcceptedKey) || ReadBool(LinusFirstNightKey)
            || _activeLinusNightEvent is not null || Game1.eventUp
            || Game1.activeClickableMenu is not null
            || Game1.timeOfDay < 2200
            || Game1.currentLocation?.NameOrUniqueName != "Mountain")
            return;

        NPC? linus = Game1.getCharacterFromName("Linus");
        if (linus is null)
            return;

        // First-night vignette at Linus's campsite. This is a staged scene,
        // not a forced sleep or a change to the game's clock.
        string script =
            "none/31 21/farmer 30 21 2 Linus 32 21 0/" +
            "speak Linus \"Палатка небольшая, но здесь можно укрыться от ветра. Располагайся у входа.\"/" +
            "pause 700/" +
            "speak Linus \"Я оставлю тебе одеяло. Не стесняйся — сегодня тебе не придётся спать под открытым небом.\"/" +
            "pause 900/" +
            "fade 1000/pause 1200/fade 1000/" +
            "speak Linus \"Ночь бывает долгой, но утро всё равно наступит. Отдыхай.\"";

        Event night = new Event(script, "HL_Linus_FirstNight", Game1.currentLocation.NameOrUniqueName);
        _activeLinusNightEvent = night;
        Game1.currentLocation.currentEvent = night;
        Game1.currentLocation.startEvent(night);
        Monitor.Log("Started Linus's first-night campsite scene.", LogLevel.Info);
    }

    private void FinishLinusFirstNightEvent()
    {
        if (_activeLinusNightEvent is null || Game1.CurrentEvent is not null)
            return;

        _activeLinusNightEvent = null;
        WriteBool(LinusFirstNightKey, true);
        Monitor.Log("Completed Linus's first-night scene.", LogLevel.Info);
    }

    private void OpenFarmSaleSign()
    {
        if (ReadBool(FarmPurchasedKey))
        {
            Game1.drawObjectDialogue("Земля уже принадлежит тебе. На табличке висит надпись: «Продано».");
            return;
        }

        if (Game1.player.getFriendshipHeartLevelForNPC("Lewis") < 8)
        {
            Game1.drawObjectDialogue("На табличке написано: «Участок пока не выставлен на продажу». Похоже, сначала нужно заслужить доверие Льюиса.");
            return;
        }

        Game1.currentLocation.createQuestionDialogue(
            "Объявление от мэра Льюиса: участок старой фермы выставлен на продажу за 1 500 000 з. После покупки доступ к ферме будет открыт. Приобрести участок?",
            new[]
            {
                new Response("HL_Farm_Buy", "Купить — 1 500 000 з."),
                new Response("HL_Farm_No", "Не сейчас")
            },
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                if (answer != "HL_Farm_Buy")
                    return;

                if (farmer.Money < FarmPrice)
                {
                    Game1.drawObjectDialogue("Недостаточно денег. Для покупки нужно 1 500 000 з.");
                    return;
                }

                farmer.Money -= FarmPrice;
                WriteBool(FarmPurchasedKey, true);
                Game1.drawObjectDialogue("Сделка оформлена! Ферма теперь принадлежит тебе. Льюис передаст документы завтра.");
                Game1.addHUDMessage(new HUDMessage("Теперь у тебя есть собственная ферма!", HUDMessage.newQuest_type));
                Monitor.Log("Player purchased the farm through the sale-sign action for 1,500,000g.", LogLevel.Info);
            })
        );
    }

    private bool TryShowFarmPurchaseReaction(NPC npc)
    {
        if (npc.Name is "Lewis" or "Linus" or "Robin" or "Clint")
            return false;

        string key = "farm_reaction_" + npc.Name;
        if (ReadBool(key))
            return false;

        WriteBool(key, true);
        string line = npc.Name == "Pierre"
            ? "Я слышал, что ты купил ферму. Вот это поворот!"
            : "Говорят, у тебя теперь собственная ферма. Не ожидал такого!";
        npc.CurrentDialogue.Push(new Dialogue(npc, null, line));
        Game1.drawDialogue(npc);
        return true;
    }

    private void CompleteOddJob()
    {
        int today = Game1.Date.TotalDays;
        if (ReadInt(OddJobDayKey) == today)
        {
            Game1.drawObjectDialogue("Сегодня ты уже выполнял подработку. Возвращайся завтра.");
            return;
        }

        int woodCount = Game1.player.Items
            .Where(item => item?.QualifiedItemId == "(O)388")
            .Sum(item => item!.Stack);
        if (woodCount < 10)
        {
            Game1.drawObjectDialogue("Клинт предлагает принести 10 единиц древесины. За работу он заплатит 500 з.");
            return;
        }

        int remaining = 10;
        for (int i = Game1.player.Items.Count - 1; i >= 0 && remaining > 0; i--)
        {
            Item? item = Game1.player.Items[i];
            if (item?.QualifiedItemId != "(O)388")
                continue;
            int take = Math.Min(item.Stack, remaining);
            item.Stack -= take;
            remaining -= take;
            if (item.Stack <= 0)
                Game1.player.Items[i] = null;
        }

        Game1.player.Money += 500;
        WriteInt(OddJobDayKey, today);
        WriteBool(OddJobCompletedKey, true);
        Game1.drawObjectDialogue("Клинт: Отлично, древесина как раз нужна. Вот твои 500 з. Хорошая работа.");
        Monitor.Log("Completed daily odd job: delivered 10 wood for 500g.", LogLevel.Info);
    }

    private void OpenClintQuarryMenu(NPC clint)
    {
        if (!Context.IsWorldReady || Game1.activeClickableMenu != null)
            return;

        if (!ReadBool(QuarryPermanentKey) && IsQuarryRentalExpired())
        {
            OpenQuarryEvictionDialogue(clint);
            return;
        }

        string prompt = ReadBool(QuarryPermanentKey)
            ? "Ты уже приобрёл постоянное право жить в карьере. Чем ещё могу помочь?"
            : "Насчёт карьера? Могу предложить временную аренду или постоянное место для жизни.";

        Response[] responses =
        {
            new("HL_Quarry_Rent", "Арендовать карьер — 2 500 з. / 7 дней"),
            new("HL_Quarry_Buy", "Постоянное проживание — 500 000 з."),
            new("HL_Quarry_Status", "Проверить срок аренды"),
            new("HL_Tools", "Купить инструменты"),
            new("HL_OddJob", "Подработка: 10 древесины — 500 з."),
            new("HL_Quarry_Leave", "Ничего, спасибо")
        };

        Game1.currentLocation.createQuestionDialogue(
            prompt,
            responses,
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                switch (answer)
                {
                    case "HL_Quarry_Rent":
                        RentQuarry();
                        break;
                    case "HL_Quarry_Buy":
                        BuyQuarryResidence();
                        break;
                    case "HL_Quarry_Status":
                        ShowQuarryStatus();
                        break;
                    case "HL_Tools":
                        OpenToolPurchaseMenu(clint);
                        break;
                    case "HL_OddJob":
                        CompleteOddJob();
                        break;
                }
            }),
            clint
        );
    }

    private void OpenToolPurchaseMenu(NPC clint)
    {
        Response[] responses =
        {
            new("HL_Buy_CopperPickaxe", ReadBool(CopperPickaxeKey) ? "Медная кирка — уже куплена" : "Медная кирка — 20 000 з."),
            new("HL_Buy_CopperAxe", ReadBool(CopperAxeKey) ? "Медный топор — уже куплен" : "Медный топор — 15 000 з."),
            new("HL_Buy_CopperWateringCan", ReadBool(CopperWateringCanKey) ? "Медная лейка — уже куплена" : "Медная лейка — 25 000 з."),
            new("HL_Tools_Back", "Назад")
        };
        Game1.currentLocation.createQuestionDialogue("Выбирай инструмент. Каждый продаётся сразу медного качества.", responses,
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                switch (answer)
                {
                    case "HL_Buy_CopperPickaxe": PurchaseTool(CopperPickaxeKey, "(T)CopperPickaxe", 20000, "медную кирку"); break;
                    case "HL_Buy_CopperAxe": PurchaseTool(CopperAxeKey, "(T)CopperAxe", 15000, "медный топор"); break;
                    case "HL_Buy_CopperWateringCan": PurchaseTool(CopperWateringCanKey, "(T)CopperWateringCan", 25000, "медную лейку"); break;
                }
                if (answer != "HL_Tools_Back") OpenToolPurchaseMenu(clint);
            }), clint);
    }

    private void PurchaseTool(string key, string itemId, int price, string displayName)
    {
        if (ReadBool(key)) { Game1.drawObjectDialogue("Ты уже купил " + displayName + "."); return; }
        if (Game1.player.Money < price) { Game1.drawObjectDialogue("Не хватает денег. Цена: " + price.ToString("N0") + " з."); return; }
        if (!Game1.player.addItemToInventoryBool(ItemRegistry.Create<Tool>(itemId))) { Game1.drawObjectDialogue("Освободи место в инвентаре."); return; }
        Game1.player.Money -= price;
        WriteBool(key, true);
        Game1.drawObjectDialogue("Покупка завершена: " + displayName + ". Инструмент останется у тебя.");
        Monitor.Log("Purchased " + itemId + " for " + price + "g.", LogLevel.Info);
    }

    private void OpenQuarryEvictionDialogue(NPC clint)
    {
        Game1.currentLocation.createQuestionDialogue(
            "Неделя закончилась. Договор истёк. Заплати 2 500 з. за следующие семь дней или освободи карьер. Если уйдёшь сейчас, сможешь вернуться и оплатить аренду позже.",
            new[]
            {
                new Response("HL_Quarry_EvictionPay", "Заплатить — 2 500 з."),
                new Response("HL_Quarry_EvictionLeave", "Уйти")
            },
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                if (answer == "HL_Quarry_EvictionPay")
                    RentQuarry();
            }),
            clint
        );
    }

    private bool IsQuarryRentalExpired()
    {
        // No saved expiry means the player has never rented the Quarry.
        // Treat that state as expired too, otherwise a fresh save can enter
        // and use the Quarry without paying Clint.
        int expiry = ReadInt(QuarryExpiryKey);
        return expiry <= Game1.Date.TotalDays;
    }


    private void OpenOutdoorBuildingMenu(NPC robin)
    {
        Response[] responses =
        {
            new("HL_Build_LinusHouse", "Дом Линуса — построить в горах"),
            new("HL_Build_Beach", "Пляж"),
            new("HL_Build_Mountain", "Горы"),
            new("HL_Build_Forest", "Лес"),
            new("HL_Build_Quarry", "Карьер"),
            new("HL_Build_Town", "Город"),
            new("HL_Build_Cancel", "Отмена")
        };

        Game1.currentLocation.createQuestionDialogue(
            "Робин: Где будем строить? Ферма недоступна. Я могу открыть строительное меню для выбранной местности.",
            responses,
            (GameLocation.afterQuestionBehavior)((farmer, answer) =>
            {
                bool linusHouseProject = answer == "HL_Build_LinusHouse";
                string locationName = linusHouseProject ? "Mountain" : answer switch
                {
                    "HL_Build_Beach" => "Beach",
                    "HL_Build_Mountain" => "Mountain",
                    "HL_Build_Forest" => "Forest",
                    "HL_Build_Quarry" => "Quarry",
                    "HL_Build_Town" => "Town",
                    _ => ""
                };

                if (string.IsNullOrEmpty(locationName))
                    return;

                if (linusHouseProject && !ReadBool(FarmPurchasedKey))
                {
                    Game1.drawObjectDialogue("Робин: Сначала купи ферму у мэра Льюиса. Только после этого мы сможем обсудить строительство отдельного дома для Линуса.");
                    return;
                }

                if (linusHouseProject && !ReadBool(LinusFirstNightKey))
                {
                    Game1.drawObjectDialogue("Робин: Сначала поговори с Линусом и проведи первую ночь у его палатки. Я не стану начинать строительство, пока он не согласится на переезд.");
                    return;
                }

                if (locationName == "Quarry" && !ReadBool(QuarryPermanentKey)
                    && ReadInt(QuarryExpiryKey) <= Game1.Date.TotalDays)
                {
                    Game1.drawObjectDialogue("Сначала арендуй карьер у Клинта. Строить там можно только во время действующей аренды или после покупки постоянного проживания.");
                    return;
                }

                GameLocation target = Game1.getLocationFromName(locationName);
                if (target is null || !IsOutdoorPlantingLocation(target))
                {
                    Game1.drawObjectDialogue("Это место недоступно для строительства.");
                    return;
                }

                if (linusHouseProject)
                    Monitor.Log("Robin opened the vanilla construction menu on Mountain for the Linus house project.", LogLevel.Info);

                Game1.activeClickableMenu = new CarpenterMenu("Robin", target);
            }),
            robin
        );
    }

    private static bool IsOutdoorPlantingLocation(GameLocation location)
    {
        if (!location.IsOutdoors || location.IsFarm)
            return false;

        return location.NameOrUniqueName is "Beach" or "Mountain" or "Forest" or "Town"
            or "BusStop" or "Railroad" or "Backwoods" or "Woods"
            or "IslandSouth" or "IslandWest" or "IslandNorth" or "Quarry";
    }

    private static void AllowOutdoorPlantingPostfix(
        GameLocation __instance,
        string itemId,
        bool isGardenPot,
        bool defaultAllowed,
        ref string deniedMessage,
        ref bool __result)
    {
        if (!__result && IsOutdoorPlantingLocation(__instance))
        {
            __result = true;
            deniedMessage = null;
        }
    }

    private static void MakeOutdoorTilesDiggablePostfix(
        GameLocation __instance,
        int xTile,
        int yTile,
        string propertyName,
        string layerName,
        ref string __result)
    {
        if (__result != null || propertyName != "Diggable" || layerName != "Back"
            || !IsOutdoorPlantingLocation(__instance)
            || __instance.getTileIndexAt(xTile, yTile, "Back") < 0
            || __instance.isWaterTile(xTile, yTile))
            return;

        string terrainType = __instance.doesTileHaveProperty(xTile, yTile, "Type", "Back");
        if (terrainType != "Wood" && terrainType != "Stone")
            __result = "T";
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer)
            return;

        EnforceToolRules();

        bool hasStarted = ReadBool(StartedKey);
        if (Config.StartAtLinusTent && !hasStarted)
        {
            Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
            WriteBool(StartedKey, true);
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
        EvictPlayerIfQuarryLeaseExpired();
        int reputation = ReadInt(ReputationKey);
        if (reputation < 10)
            WriteInt(ReputationKey, reputation + 1);
    }

    private void EvictPlayerIfQuarryLeaseExpired()
    {
        if (!ReadBool(QuarryPermanentKey)
            && IsQuarryRentalExpired()
            && Game1.currentLocation?.NameOrUniqueName == "Quarry"
            && !_redirectingFarmWarp)
        {
            _redirectingFarmWarp = true;
            try
            {
                Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
                Game1.addHUDMessage(new HUDMessage("Срок аренды истёк. Ты выселен из карьера.", HUDMessage.error_type));
            }
            finally
            {
                _redirectingFarmWarp = false;
            }
        }
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer || !e.IsMultipleOf(60))
            return;

        TryStartLinusIntroductionAtCamp();
        FinishLinusIntroductionEvent();
        TryStartLinusFirstNightEvent();
        FinishLinusFirstNightEvent();
        EnforceToolRules();
    }

    private void OnPlayerWarped(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer || _redirectingFarmWarp)
            return;

        string destination = e.NewLocation.NameOrUniqueName;
        bool enteringUnownedFarm = Config.BlockFarmAccess
            && !ReadBool(FarmPurchasedKey)
            && (destination == "Farm" || destination == "FarmHouse");

        if (enteringUnownedFarm)
        {
            _redirectingFarmWarp = true;
            try
            {
                Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
                Game1.addHUDMessage(new HUDMessage(
                    "Это частная собственность. Сначала купи ферму у мэра.",
                    HUDMessage.error_type
                ));
            }
            finally
            {
                _redirectingFarmWarp = false;
            }
            return;
        }

        bool enteringExpiredQuarry = destination == "Quarry"
            && !ReadBool(QuarryPermanentKey)
            && IsQuarryRentalExpired();

        if (!enteringExpiredQuarry)
            return;

        _redirectingFarmWarp = true;
        try
        {
            Game1.warpFarmer("Mountain", Config.SpawnTileX, Config.SpawnTileY, false);
            Game1.addHUDMessage(new HUDMessage(
                "Срок аренды закончился. Сначала договорись с Клинтом о продлении.",
                HUDMessage.error_type
            ));
        }
        finally
        {
            _redirectingFarmWarp = false;
        }
    }

    private void EnforceToolRules()
    {
        Farmer player = Game1.player;

        // Keep the two promised starter tools available even if the save was
        // created without a scythe, or another mod removed one from inventory.
        bool hasHoe = player.Items.Any(item => item is Hoe);
        bool hasScythe = player.Items.Any(item => item is MeleeWeapon weapon && weapon.isScythe());

        if (!hasHoe && !player.addItemToInventoryBool(ItemRegistry.Create<Tool>("(T)Hoe")))
            Monitor.Log("Could not restore the starter hoe because the inventory is full.", LogLevel.Warn);

        if (!hasScythe && !player.addItemToInventoryBool(ItemRegistry.Create<Tool>("(T)Scythe")))
            Monitor.Log("Could not restore the starter scythe because the inventory is full.", LogLevel.Warn);

        for (int i = player.Items.Count - 1; i >= 0; i--)
        {
            Item? item = player.Items[i];
            if (item is not Tool)
                continue;

            bool allowed = item is Hoe || (item is MeleeWeapon weapon && weapon.isScythe())
                || (item.QualifiedItemId == "(T)CopperPickaxe" && ReadBool(CopperPickaxeKey))
                || (item.QualifiedItemId == "(T)CopperAxe" && ReadBool(CopperAxeKey))
                || (item.QualifiedItemId == "(T)CopperWateringCan" && ReadBool(CopperWateringCanKey));
            if (!allowed)
            {
                player.Items[i] = null;
                Monitor.Log($"Removed unavailable tool: {item.DisplayName}.", LogLevel.Trace);
            }
        }
    }


    private sealed class SaveValue<T>
    {
        public T? Value { get; set; }
    }

    private bool ReadBool(string key) => Helper.Data.ReadSaveData<SaveValue<bool>>(key)?.Value ?? false;
    private int ReadInt(string key) => Helper.Data.ReadSaveData<SaveValue<int>>(key)?.Value ?? 0;
    private void WriteBool(string key, bool value) => Helper.Data.WriteSaveData(key, new SaveValue<bool> { Value = value });
    private void WriteInt(string key, int value) => Helper.Data.WriteSaveData(key, new SaveValue<int> { Value = value });

    private bool IsAtClintShop() => Game1.currentLocation?.NameOrUniqueName == "Blacksmith";

    private void RentQuarry()
    {
        if (ReadBool(QuarryPermanentKey))
        {
            Game1.drawObjectDialogue("Карьер уже принадлежит тебе навсегда.");
            return;
        }

        if (Game1.player.Money < QuarryRentalPrice)
        {
            Game1.drawObjectDialogue("Не хватает денег. Аренда стоит 2 500 з.");
            return;
        }

        int currentExpiry = ReadInt(QuarryExpiryKey);
        int newExpiry = Math.Max(currentExpiry, Game1.Date.TotalDays) + QuarryRentalDays;

        Game1.player.Money -= QuarryRentalPrice;
        WriteInt(QuarryExpiryKey, newExpiry);
        WriteBool(QuarryExpiryNoticeKey, false);
        Game1.drawObjectDialogue("Договорились. Карьер в твоём распоряжении на 7 дней.");
        Monitor.Log($"Quarry rented until game day {newExpiry}.", LogLevel.Info);
    }

    private void BuyQuarryResidence()
    {
        if (ReadBool(QuarryPermanentKey))
        {
            Game1.drawObjectDialogue("Ты уже приобрёл постоянное право жить в карьере.");
            return;
        }

        if (Game1.player.Money < QuarryPermanentPrice)
        {
            Game1.drawObjectDialogue("Не хватает денег. Постоянное проживание стоит 500 000 з.");
            return;
        }

        Game1.player.Money -= QuarryPermanentPrice;
        WriteBool(QuarryPermanentKey, true);
        WriteInt(QuarryExpiryKey, 0);
        Game1.drawObjectDialogue("Сделка заключена. Право жить в карьере теперь твоё навсегда.");
        Monitor.Log("Permanent quarry residence purchased.", LogLevel.Info);
    }

    private void ShowQuarryStatus()
    {
        if (ReadBool(QuarryPermanentKey))
        {
            Game1.drawObjectDialogue("У тебя постоянное право жить в карьере.");
            return;
        }

        int expiry = ReadInt(QuarryExpiryKey);
        int daysLeft = Math.Max(0, expiry - Game1.Date.TotalDays);
        Game1.drawObjectDialogue(daysLeft > 0
            ? $"Аренда карьера действует ещё {daysLeft} дн."
            : expiry > 0
                ? "Аренда закончилась. Вернись к Клинту и заплати 2 500 з. за следующие семь дней."
                : "Сейчас у тебя нет действующей аренды карьера.");
    }

    private void UpdateQuarryRentalExpiry()
    {
        if (ReadBool(QuarryPermanentKey))
            return;

        int expiry = ReadInt(QuarryExpiryKey);
        if (expiry > 0 && Game1.Date.TotalDays >= expiry && !ReadBool(QuarryExpiryNoticeKey))
        {
            WriteBool(QuarryExpiryNoticeKey, true);
            Game1.addHUDMessage(new HUDMessage("Срок аренды карьера закончился. Клинт требует оплатить продление или освободить жильё.", HUDMessage.error_type));
            Monitor.Log("Quarry rental expired; renewal is available from Clint.", LogLevel.Info);
        }
    }

    private void OnStatusCommand(string command, string[] args)
    {
        int expiry = ReadInt(QuarryExpiryKey);
        bool permanent = ReadBool(QuarryPermanentKey);
        string quarry = permanent ? "permanent" : expiry > Game1.Date.TotalDays ? $"rented until day {expiry}" : "not rented";
        Monitor.Log($"Homeless Life 0.8.2 — farm access restriction and hoe/scythe-only tool rules enabled; quarry: {quarry}.", LogLevel.Info);
    }
}
