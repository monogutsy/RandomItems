using RandomMobDrops.Models;
using Terraria.ID;

namespace RandomMobDrops.Config;

public static class ConfigValidator
{
    public static List<string> Validate(Config config)
    {
        var errors = new List<string>();

        if (config.MinDropsPerKill < 1)
            errors.Add($"MinDropsPerKill ({config.MinDropsPerKill}) must be >= 1.");

        if (config.MinDropsPerKill > config.MaxDropsPerKill)
            errors.Add($"MinDropsPerKill ({config.MinDropsPerKill}) must be <= MaxDropsPerKill ({config.MaxDropsPerKill}).");

        if (config.MinStack < 1)
            errors.Add($"MinStack ({config.MinStack}) must be >= 1.");

        if (config.MinStack > config.MaxStack)
            errors.Add($"MinStack ({config.MinStack}) must be <= MaxStack ({config.MaxStack}).");

        if (!config.UseAllItems)
        {
            ValidatePool(config.PreHardmodeLootPool, "PreHardmodeLootPool", errors);
            ValidatePool(config.HardmodeLootPool, "HardmodeLootPool", errors);
            ValidatePool(config.PostMoonLordLootPool, "PostMoonLordLootPool", errors);
            ValidatePool(config.BossLootPool, "BossLootPool", errors);
        }

        return errors;
    }

    private static void ValidatePool(List<LootEntry> pool, string poolName, List<string> errors)
    {
        if (pool.Count == 0)
        {
            errors.Add($"{poolName} must contain at least one entry.");
            return;
        }

        for (int i = 0; i < pool.Count; i++)
        {
            LootEntry entry = pool[i];
            string entryLabel = $"{poolName}[{i}] (ItemId={entry.ItemId})";

            if (entry.Weight <= 0)
                errors.Add($"{entryLabel}: Weight ({entry.Weight}) must be > 0.");

            if (entry.MinStack < 1)
                errors.Add($"{entryLabel}: MinStack ({entry.MinStack}) must be >= 1.");

            if (entry.MinStack > entry.MaxStack)
                errors.Add($"{entryLabel}: MinStack ({entry.MinStack}) must be <= MaxStack ({entry.MaxStack}).");

            if (entry.ItemId < 1 || entry.ItemId >= ItemID.Count)
                errors.Add($"{entryLabel}: ItemId ({entry.ItemId}) is outside the valid range (1 to {ItemID.Count - 1}).");
        }
    }
}
