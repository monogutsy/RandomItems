using System.Text.Json.Serialization;

namespace RandomMobDrops.Models;

public sealed class LootEntry
{
    [JsonPropertyName("ItemId")]
    public int ItemId { get; set; }

    [JsonPropertyName("MinStack")]
    public int MinStack { get; set; }

    [JsonPropertyName("MaxStack")]
    public int MaxStack { get; set; }

    [JsonPropertyName("Weight")]
    public double Weight { get; set; }
}
