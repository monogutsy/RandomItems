namespace RandomMobDrops.Models;

public sealed class WeightedLootPool
{
    private readonly LootEntry[] _entries;
    private readonly double[] _cumulativeWeights;
    private readonly double _totalWeight;

    public int Count => _entries.Length;

    public WeightedLootPool(IReadOnlyList<LootEntry> entries)
    {
        _entries = new LootEntry[entries.Count];
        _cumulativeWeights = new double[entries.Count];

        double running = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            _entries[i] = entries[i];
            running += entries[i].Weight;
            _cumulativeWeights[i] = running;
        }
        _totalWeight = running;
    }

    public LootEntry SelectOne()
    {
        double roll = Random.Shared.NextDouble() * _totalWeight;
        int index = Array.BinarySearch(_cumulativeWeights, roll);
        if (index < 0) index = ~index;
        if (index >= _entries.Length) index = _entries.Length - 1;
        return _entries[index];
    }
}
