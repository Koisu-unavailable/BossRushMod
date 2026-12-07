using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using BossRush.Systems;
using System;
using System.Collections.ObjectModel;
using Luminance.Common.Utilities;
using Terraria.UI.Chat;
using Terraria.GameContent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BossRush.Items
{
    public class BossRushSummon : ModItem
    {
        private static readonly int[] RedPotionBuffs =
        [
            BuffID.ObsidianSkin,
            BuffID.Regeneration,
            BuffID.Swiftness,
            BuffID.Ironskin,
            BuffID.ManaRegeneration,
            BuffID.MagicPower,
            BuffID.Featherfall,
            BuffID.Spelunker,
            BuffID.Archery,
            BuffID.Heartreach,
            BuffID.Hunter,
            BuffID.Endurance,
            BuffID.Lifeforce,
            BuffID.Inferno,
            BuffID.Mining,
            BuffID.Rage,
            BuffID.Wrath,
            BuffID.Dangersense
        ];

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.SuspiciousLookingEye);
            Item.rare = ItemRarityID.Master;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.maxStack = 1;
            Item.consumable = false;
        }
        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            if (line.Text.StartsWith("Mind"))
            {
                ChatManager.DrawColorCodedStringWithShadow(
                    Main.spriteBatch,
                    line.Font,
                    line.Text,
                    new Vector2(line.X, line.Y),
                    Color.PaleVioletRed.HueShift((float)Math.Sin(Main.time * 0.07)), // 0.07 makes it not too flashy
                    0f,
                    line.Origin,
                    line.BaseScale);
                return false;
            }
            return true;
        }
        public override bool? UseItem(Player player)
        {
            if (HasFoodBuff(player))
            {
                for (int i = 0; i < 3; i++)
                {
                    int buff = RedPotionBuffs[Main.rand.Next(RedPotionBuffs.Length)];
                    player.AddBuff(buff, 30 * 60);
                }

                return true;
            }

            var bossRushSystem = ModContent.GetInstance<BossRushSystem>();
            if (!bossRushSystem.IsBossRushMode)
            {
                bossRushSystem.StartBossRush(player);
                return true;
            }
            else
            {
                var reason = new PlayerDeathReason
                {
                    CustomReason = Language
                        .GetText("Mods.BossRush.Misc.overdosed")
                        .WithFormatArgs(player.name)
                        .ToNetworkText()
                };
                player.KillMe(reason, Math.Pow(2, 30), 0);
                return true;
            }
        }

        private static bool HasFoodBuff(Player player)
        {
            return player.HasBuff(BuffID.WellFed)
                || player.HasBuff(BuffID.WellFed2)
                || player.HasBuff(BuffID.WellFed3);
        }
    }
}
