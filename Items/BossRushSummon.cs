using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using BossRush.Systems;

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
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.value = Item.buyPrice(1,0,0,0);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddCondition(Condition.DownedMoonLord);
            recipe.Register();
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
                player.KillMe(reason, 2^30, 0);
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
