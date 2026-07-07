using Terraria;
using Terraria.ID;

namespace RandomMobDrops.Utilities;

public static class Extensions
{
    public static string ToItemName(this int itemId)
    {
        if (ContentSamples.ItemsByType.TryGetValue(itemId, out Item? sampleItem) && sampleItem != null)
            return !string.IsNullOrEmpty(sampleItem.Name) ? sampleItem.Name : $"Item#{itemId}";

        return $"Item#{itemId}";
    }
}
