using RandomMobDrops.Config;
using RandomMobDrops.Models;
using Terraria;
using Terraria.ID;

namespace RandomMobDrops.Services;

public static class NPCClassifier
{
    private static readonly HashSet<int> CritterIds = new()
    {
        NPCID.Bunny,
        NPCID.BunnySlimed,
        NPCID.BunnyXmas,
        NPCID.PartyBunny,
        NPCID.GoldBunny,
        NPCID.Bird,
        NPCID.BirdBlue,
        NPCID.BirdRed,
        NPCID.GoldBird,
        NPCID.Seagull,
        NPCID.Seagull2,
        NPCID.Owl,
        NPCID.TownBunny,
        NPCID.Goldfish,
        NPCID.GoldfishWalker,
        NPCID.GoldGoldfish,
        NPCID.Squirrel,
        NPCID.SquirrelRed,
        NPCID.SquirrelGold,
        NPCID.Frog,
        NPCID.GoldFrog,
        NPCID.Duck,
        NPCID.Duck2,
        NPCID.DuckWhite,
        NPCID.DuckWhite2,
        NPCID.Penguin,
        NPCID.PenguinBlack,
        NPCID.Butterfly,
        NPCID.GoldButterfly,
        NPCID.Firefly,
        NPCID.LightningBug,
        NPCID.Snail,
        NPCID.GlowingSnail,
        NPCID.WaterStrider,
        NPCID.GoldWaterStrider,
        NPCID.Seahorse,
        NPCID.Worm,
        NPCID.TruffleWorm,
        NPCID.EnchantedNightcrawler,
        NPCID.Buggy,
        NPCID.Sluggy,
        NPCID.Grubby,
        NPCID.Mouse,
        NPCID.GoldMouse,
        NPCID.Scorpion,
        NPCID.ScorpionBlack,
        NPCID.Grasshopper,
        NPCID.GoldGrasshopper,
        NPCID.BlackDragonfly,
        NPCID.BlueDragonfly,
        NPCID.GreenDragonfly,
        NPCID.OrangeDragonfly,
        NPCID.RedDragonfly,
        NPCID.YellowDragonfly,
        NPCID.GoldDragonfly,
        NPCID.LadyBug,
        NPCID.GoldLadyBug,
        NPCID.Maggot,
        NPCID.Pupfish,
        NPCID.Grebe,
        NPCID.Grebe2,
        NPCID.Rat,
        NPCID.Turtle,
        NPCID.TurtleJungle,
        NPCID.SeaTurtle,
        NPCID.Stinkbug,
        NPCID.EmpressButterfly
    };

    public static bool IsCritter(int netId)
    {
        return CritterIds.Contains(netId);
    }

    public static bool TryClassify(NPC npc, RuntimeConfig config, out WeightedLootPool? pool)
    {
        pool = null;

        if (npc.townNPC)
            return false;

        if (config.IgnoreCritters && CritterIds.Contains(npc.netID))
            return false;

        if (config.IgnoreStatueSpawns && npc.SpawnedFromStatue)
            return false;

        if (config.ExcludedNPCIds.Contains(npc.netID))
            return false;

        if (!config.UseAllItems)
        {
            if (npc.boss)
            {
                pool = config.BossPool;
                return true;
            }

            ProgressionTier tier = GetCurrentTier();
            pool = tier switch
            {
                ProgressionTier.PostMoonLord => config.PostMoonLordPool,
                ProgressionTier.Hardmode => config.HardmodePool,
                _ => config.PreHardmodePool
            };
        }

        return true;
    }

    public static ProgressionTier GetCurrentTier()
    {
        if (NPC.downedMoonlord) return ProgressionTier.PostMoonLord;
        if (Main.hardMode) return ProgressionTier.Hardmode;
        return ProgressionTier.PreHardmode;
    }
}
