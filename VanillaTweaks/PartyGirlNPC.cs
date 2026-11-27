using System.Linq;
using BossRush.Items;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace BossRush.VanillaTweaks;


class PartyGirlNPC : GlobalNPC
{
    public override void ModifyShop(NPCShop shop)
    {
        if (shop.NpcType == NPCID.PartyGirl)
        {
            shop.Add(new NPCShop.Entry(
                ModContent.ItemType<BossRushSummon>(),
                Condition.DownedMoonLord
            ));
        }

    }
    public override void GetChat(NPC npc, ref string chat)
    {
        base.GetChat(npc, ref chat);
    }

}