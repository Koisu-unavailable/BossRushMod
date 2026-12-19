using System.IO;
using BossRush.Systems;
using log4net;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Content.Readers;
using Terraria;
using Terraria.Chat;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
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
                    new Terraria.Graphics.Shaders.ScreenShaderData(flashbangShader, "Pass1"), EffectPriority.VeryHigh);
                Asset<Effect> glitchShader = this.Assets.Request<Effect>("Assets/Shaders/PixelGlitch");
                Filters.Scene["BossRush:Glitch"] = new Filter(
                    new Terraria.Graphics.Shaders.ScreenShaderData(glitchShader, "P0"), EffectPriority.VeryHigh);
                    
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
                case "photo":
                    ChatHelper.DisplayMessageOnClient(
                        NetworkText.From("PHOTOSENSITIVTY WARNING: Some effects used in this mod may upset some players. They can be disabled in the mods config."), Color.Red, whoAmI);
                    break;
                default:
                    Logger.Fatal("Unkown packet");
                    break;
            }

        }


    }
}
