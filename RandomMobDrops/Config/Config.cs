using System.Text.Json.Serialization;
using RandomMobDrops.Models;

namespace RandomMobDrops.Config;

public sealed class Config
{
    [JsonPropertyName("Enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("SuppressVanillaDrops")]
    public bool SuppressVanillaDrops { get; set; } = true;

    [JsonPropertyName("MinDropsPerKill")]
    public int MinDropsPerKill { get; set; } = 1;

    [JsonPropertyName("MaxDropsPerKill")]
    public int MaxDropsPerKill { get; set; } = 3;

    [JsonPropertyName("IgnoreCritters")]
    public bool IgnoreCritters { get; set; } = true;

    [JsonPropertyName("IgnoreStatueSpawns")]
    public bool IgnoreStatueSpawns { get; set; } = true;

    [JsonPropertyName("IgnoreTownNPCs")]
    public bool IgnoreTownNPCs { get; set; } = true;

    [JsonPropertyName("UseAllItems")]
    public bool UseAllItems { get; set; } = true;

    [JsonPropertyName("MinStack")]
    public int MinStack { get; set; } = 1;

    [JsonPropertyName("MaxStack")]
    public int MaxStack { get; set; } = 5;

    [JsonPropertyName("ExcludedNPCs")]
    public List<int> ExcludedNPCs { get; set; } = new();

    [JsonPropertyName("PreHardmodeLootPool")]
    public List<LootEntry> PreHardmodeLootPool { get; set; } = new();

    [JsonPropertyName("HardmodeLootPool")]
    public List<LootEntry> HardmodeLootPool { get; set; } = new();

    [JsonPropertyName("PostMoonLordLootPool")]
    public List<LootEntry> PostMoonLordLootPool { get; set; } = new();

    [JsonPropertyName("BossLootPool")]
    public List<LootEntry> BossLootPool { get; set; } = new();
}
