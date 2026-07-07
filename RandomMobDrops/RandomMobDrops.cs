using System.Text.Json;
using RandomMobDrops.Commands;
using RandomMobDrops.Config;
using RandomMobDrops.Models;
using RandomMobDrops.Services;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

namespace RandomMobDrops;

[ApiVersion(2, 1)]
public sealed class RandomMobDropsPlugin : TerrariaPlugin
{
    public override string Name => "RandomMobDrops";
    public override Version Version => new(1, 0, 0);
    public override string Author => "MonoGutsy";
    public override string Description => "Rewards players with guaranteed, weighted-random loot on every valid NPC kill.";

    private volatile RuntimeConfig? _activeConfig;
    private CommandHandler? _commandHandler;
    private readonly HashSet<int> _processedNpcs = new();

    private string ConfigPath => Path.Combine(TShock.SavePath, "RandomMobDrops.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public RandomMobDropsPlugin(Main game) : base(game)
    {
    }

    public override void Initialize()
    {
        LoadOrCreateConfig(null);
        LootManager.InitializeItemDatabase();

        _commandHandler = new CommandHandler(() => _activeConfig!, ReloadConfig);

        ServerApi.Hooks.NpcLootDrop.Register(this, OnNpcLootDrop);
        ServerApi.Hooks.NpcKilled.Register(this, OnNpcKilled);
        _commandHandler.Register();

        TShock.Log.Info("[RandomMobDrops] Plugin initialized. Random items will drop on every NPC kill.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ServerApi.Hooks.NpcLootDrop.Deregister(this, OnNpcLootDrop);
            ServerApi.Hooks.NpcKilled.Deregister(this, OnNpcKilled);
            _commandHandler?.Deregister();
        }
        base.Dispose(disposing);
    }

    private void OnNpcLootDrop(NpcLootDropEventArgs args)
    {
        RuntimeConfig? config = _activeConfig;
        if (config == null || !config.Enabled)
            return;

        int itemId = args.ItemId;
        if (itemId == ItemID.CopperCoin || itemId == ItemID.SilverCoin ||
            itemId == ItemID.GoldCoin || itemId == ItemID.PlatinumCoin)
            return;

        args.Handled = true;
    }

    private void OnNpcKilled(NpcKilledEventArgs args)
    {
        try
        {
            RuntimeConfig? config = _activeConfig;
            if (config == null || !config.Enabled)
                return;

            NPC npc = args.npc;

            TShock.Log.Info($"[RandomMobDrops] NPC Killed: {npc.FullName} (type={npc.type}, netID={npc.netID})");

            if (npc.townNPC)
                return;

            if (config.IgnoreCritters && NPCClassifier.IsCritter(npc.netID))
                return;

            if (config.IgnoreStatueSpawns && npc.SpawnedFromStatue)
                return;

            if (config.ExcludedNPCIds.Contains(npc.netID))
                return;

            TSPlayer? killer = ResolveKillingPlayer(npc);
            if (killer == null)
            {
                TShock.Log.Info("[RandomMobDrops] No player found, skipping.");
                return;
            }



            int dropCount = 1;
            TShock.Log.Info($"[RandomMobDrops] Generating {dropCount} random drop for {killer.Name}");

            for (int i = 0; i < dropCount; i++)
            {
                int itemId = Random.Shared.Next(1, ItemID.Count);

                string itemName = LootManager.GetItemName(itemId);
                TShock.Log.Info($"[RandomMobDrops] Random Item Selected: {itemName} (ID:{itemId}) x1");

                int itemIndex = Item.NewItem(
                    npc.GetItemSource_Loot(),
                    (int)npc.position.X,
                    (int)npc.position.Y,
                    npc.width,
                    npc.height,
                    itemId,
                    1,
                    false,
                    0,
                    true
                );

                if (Main.netMode == 2 && itemIndex >= 0)
                {
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex, 1f);
                }

                TShock.Log.Info($"[RandomMobDrops] Item Spawned: {itemName} x1 (index={itemIndex})");
            }
        }
        catch (Exception ex)
        {
            TShock.Log.Error($"[RandomMobDrops] Exception in OnNpcKilled: {ex}");
        }
    }

    private static TSPlayer? ResolveKillingPlayer(NPC npc)
    {
        int playerIndex = npc.lastInteraction;
        if (playerIndex >= 0 && playerIndex < Main.maxPlayers)
        {
            TSPlayer? tsPlayer = TShock.Players[playerIndex];
            if (tsPlayer != null && tsPlayer.Active)
                return tsPlayer;
        }

        playerIndex = npc.FindClosestPlayer();
        if (playerIndex >= 0 && playerIndex < Main.maxPlayers)
        {
            TSPlayer? tsPlayer = TShock.Players[playerIndex];
            if (tsPlayer != null && tsPlayer.Active)
                return tsPlayer;
        }

        for (int i = 0; i < Main.maxPlayers; i++)
        {
            TSPlayer? candidate = TShock.Players[i];
            if (candidate != null && candidate.Active && candidate != TSPlayer.Server)
                return candidate;
        }

        return null;
    }

    private void LoadOrCreateConfig(TSPlayer? sender)
    {
        try
        {
            if (!File.Exists(ConfigPath))
            {
                CreateDefaultConfig();
                TShock.Log.Info("[RandomMobDrops] Default configuration file created.");
            }

            string json = File.ReadAllText(ConfigPath);
            Config.Config? rawConfig = JsonSerializer.Deserialize<Config.Config>(json, JsonOptions);

            if (rawConfig == null)
            {
                TShock.Log.Error("[RandomMobDrops] Config deserialized to null.");
                return;
            }

            List<string> errors = ConfigValidator.Validate(rawConfig);
            if (errors.Count > 0)
            {
                foreach (string error in errors)
                    TShock.Log.Error($"[RandomMobDrops] Validation: {error}");
                return;
            }

            RuntimeConfig newConfig = new(rawConfig);
            _activeConfig = newConfig;

            TShock.Log.Info($"[RandomMobDrops] Config loaded. Drops per kill: {newConfig.MinDropsPerKill}-{newConfig.MaxDropsPerKill}. Stack: {newConfig.MinStack}-{newConfig.MaxStack}.");
            sender?.SendSuccessMessage("[RandomMobDrops] Configuration reloaded successfully.");
        }
        catch (Exception ex)
        {
            TShock.Log.Error($"[RandomMobDrops] Config load failed: {ex}");
            sender?.SendErrorMessage($"[RandomMobDrops] Config load failed: {ex.Message}");
        }
    }

    private void ReloadConfig(TSPlayer sender)
    {
        LoadOrCreateConfig(sender);
    }

    private void CreateDefaultConfig()
    {
        var defaultConfig = new Config.Config
        {
            Enabled = true,
            SuppressVanillaDrops = false,
            MinDropsPerKill = 1,
            MaxDropsPerKill = 3,
            IgnoreCritters = true,
            IgnoreStatueSpawns = true,
            IgnoreTownNPCs = true,
            UseAllItems = true,
            MinStack = 1,
            MaxStack = 5,
            ExcludedNPCs = new List<int>(),
            PreHardmodeLootPool = new List<LootEntry>(),
            HardmodeLootPool = new List<LootEntry>(),
            PostMoonLordLootPool = new List<LootEntry>(),
            BossLootPool = new List<LootEntry>()
        };

        string dir = Path.GetDirectoryName(ConfigPath)!;
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string json = JsonSerializer.Serialize(defaultConfig, JsonOptions);
        File.WriteAllText(ConfigPath, json);
    }
}
