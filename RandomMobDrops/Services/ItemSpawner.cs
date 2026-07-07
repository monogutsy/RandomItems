using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace RandomMobDrops.Services;

public static class ItemSpawner
{
    public static int SpawnItem(NPC npc, int itemId, int stack)
    {
        int itemIndex = Item.NewItem(
            npc.GetItemSource_Loot(),
            (int)npc.position.X,
            (int)npc.position.Y,
            npc.width,
            npc.height,
            itemId,
            stack,
            false,
            0,
            true
        );

        if (Main.netMode == 2 && itemIndex >= 0)
        {
            NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex, 1f);
        }

        return itemIndex;
    }
}
