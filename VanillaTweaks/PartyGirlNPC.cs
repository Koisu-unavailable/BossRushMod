using System.Linq;
using BossRush.Items;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;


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
        WeightedRandom<string> text = new WeightedRandom<string>();

        text.Add(chat, 0.5f);

        if (NPC.downedMoonlord)
        {
            text.Add(Language.GetTextValue("Mods.BossRush.Misc.PartyGirlNew"));
        }

        chat = text.Get();
    }

}