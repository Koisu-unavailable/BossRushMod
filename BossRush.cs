using System.IO;
using BossRush.Systems;
using log4net;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace BossRush
{
    public class BossRush : Mod
    {
        public static ILog logger => ModContent.GetInstance<BossRush>().Logger;
        public override void Load()
        {
            
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            if (reader.ReadString() == "summon")
            {
                if (Main.dedServ)
                {
                    ModContent.GetInstance<BossRushSystem>().StartFight();
                }
                
            }

        }


    }
}
