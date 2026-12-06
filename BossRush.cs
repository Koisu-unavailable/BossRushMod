using System.IO;
using BossRush.Systems;
using log4net;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace BossRush
{
    public class BossRush : Mod
    {
        public static ILog logger => ModContent.GetInstance<BossRush>().Logger;
        public override void Load()
        {
            if (!Main.dedServ)
            {
                Asset<Effect> flashbangShader = this.Assets.Request<Effect>("Assets/Shaders/Colour");
                Filters.Scene["BossRush:Flashbang"] = new Filter(
                    new Terraria.Graphics.Shaders.ScreenShaderData(flashbangShader, "Pass1"), EffectPriority.VeryHigh );
            }
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            switch (reader.ReadString())
            {
                case "summon":
                    Logger.Info("Received summon packet");
                    if (Main.dedServ)
                    {
                        ModContent.GetInstance<BossRushSystem>().StartFight();
                    }
                    break;
                // probably wont happen ever
                case "WOFteleport":
                    Logger.Info("Received WOFteleport packet");
                    var tpPos = reader.ReadVector2();
                    int index = reader.Read7BitEncodedInt();
                    if (Main.dedServ)
                    {
                        Main.player[index].Teleport(tpPos, TeleportationStyleID.TeleportationPotion);
                    }
                    break;
                default:
                    Logger.Fatal("Unkown packet");
                    break;
            }

        }


    }
}
