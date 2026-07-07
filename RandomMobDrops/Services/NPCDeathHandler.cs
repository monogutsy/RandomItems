using RandomMobDrops.Config;
using RandomMobDrops.Models;
using Terraria;
using TShockAPI;

namespace RandomMobDrops.Services;

public sealed class NPCDeathHandler
{
    private readonly Func<RuntimeConfig> _getConfig;

    public NPCDeathHandler(Func<RuntimeConfig> getConfig)
    {
        _getConfig = getConfig;
    }
}
