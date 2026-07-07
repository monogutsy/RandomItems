using RandomMobDrops.Config;
using RandomMobDrops.Models;
using Terraria;
using Terraria.ID;

namespace RandomMobDrops.Services;

public static class LootManager
{
    public readonly struct MergedDrop
    {
        public int ItemId { get; }
        public int Stack { get; }

        public MergedDrop(int itemId, int stack)
        {
            ItemId = itemId;
            Stack = stack;
        }
    }

    private static int _maxItemId = 0;

    public static void InitializeItemDatabase()
    {
        _maxItemId = ItemID.Count - 1;
        TShockAPI.TShock.Log.Info($"[RandomMobDrops] Item database initialized: {_maxItemId} valid item IDs available.");
    }

    public static MergedDrop[] GenerateDrops(RuntimeConfig config, WeightedLootPool? pool)
    {
        int dropCount = Random.Shared.Next(config.MinDropsPerKill, config.MaxDropsPerKill + 1);

        var accumulated = new Dictionary<int, int>(dropCount);

        for (int i = 0; i < dropCount; i++)
        {
            int itemId;
            int stack;

            if (config.UseAllItems || pool == null)
            {
                itemId = Random.Shared.Next(1, _maxItemId + 1);
                stack = Random.Shared.Next(config.MinStack, config.MaxStack + 1);
            }
            else
            {
                LootEntry entry = pool.SelectOne();
                itemId = entry.ItemId;
                stack = Random.Shared.Next(entry.MinStack, entry.MaxStack + 1);
            }

            if (accumulated.TryGetValue(itemId, out int existing))
                accumulated[itemId] = existing + stack;
            else
                accumulated[itemId] = stack;
        }

        var results = new MergedDrop[accumulated.Count];
        int index = 0;
        foreach (var kvp in accumulated)
        {
            int maxStack = GetMaxStack(kvp.Key);
            int clampedStack = Math.Min(kvp.Value, maxStack);
            if (clampedStack < 1) clampedStack = 1;
            results[index] = new MergedDrop(kvp.Key, clampedStack);
            index++;
        }

        return results;
    }

    public static string[] GenerateDropsPreview(RuntimeConfig config, WeightedLootPool? pool)
    {
        MergedDrop[] drops = GenerateDrops(config, pool);
        var previews = new string[drops.Length];
        for (int i = 0; i < drops.Length; i++)
        {
            string itemName = GetItemName(drops[i].ItemId);
            previews[i] = $"{itemName} (ID:{drops[i].ItemId}) x{drops[i].Stack}";
        }
        return previews;
    }

    public static int GetMaxStack(int itemId)
    {
        if (ContentSamples.ItemsByType.TryGetValue(itemId, out Item? sampleItem) && sampleItem != null)
            return sampleItem.maxStack > 0 ? sampleItem.maxStack : 1;

        return 1;
    }

    public static string GetItemName(int itemId)
    {
        if (ContentSamples.ItemsByType.TryGetValue(itemId, out Item? sampleItem) && sampleItem != null)
            return !string.IsNullOrEmpty(sampleItem.Name) ? sampleItem.Name : $"Item#{itemId}";

        return $"Item#{itemId}";
    }
}
