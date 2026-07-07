using RandomMobDrops.Models;

namespace RandomMobDrops.Config;

public sealed class RuntimeConfig
{
    public bool Enabled { get; }
    public bool SuppressVanillaDrops { get; }
    public int MinDropsPerKill { get; }
    public int MaxDropsPerKill { get; }
    public bool IgnoreCritters { get; }
    public bool IgnoreStatueSpawns { get; }
    public bool UseAllItems { get; }
    public int MinStack { get; }
    public int MaxStack { get; }
    public HashSet<int> ExcludedNPCIds { get; }
    public WeightedLootPool? PreHardmodePool { get; }
    public WeightedLootPool? HardmodePool { get; }
    public WeightedLootPool? PostMoonLordPool { get; }
    public WeightedLootPool? BossPool { get; }

    public RuntimeConfig(Config config)
    {
        Enabled = config.Enabled;
        SuppressVanillaDrops = config.SuppressVanillaDrops;
        MinDropsPerKill = config.MinDropsPerKill;
        MaxDropsPerKill = config.MaxDropsPerKill;
        IgnoreCritters = config.IgnoreCritters;
        IgnoreStatueSpawns = config.IgnoreStatueSpawns;
        UseAllItems = config.UseAllItems;
        MinStack = config.MinStack;
        MaxStack = config.MaxStack;
        ExcludedNPCIds = new HashSet<int>(config.ExcludedNPCs);

        if (!config.UseAllItems)
        {
            if (config.PreHardmodeLootPool.Count > 0)
                PreHardmodePool = new WeightedLootPool(config.PreHardmodeLootPool);
            if (config.HardmodeLootPool.Count > 0)
                HardmodePool = new WeightedLootPool(config.HardmodeLootPool);
            if (config.PostMoonLordLootPool.Count > 0)
                PostMoonLordPool = new WeightedLootPool(config.PostMoonLordLootPool);
            if (config.BossLootPool.Count > 0)
                BossPool = new WeightedLootPool(config.BossLootPool);
        }
    }
}
