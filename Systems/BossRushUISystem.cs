using System;
using System.Collections.Generic;
using BossRush.Systems;
using BossRush.UI;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace NpcItemFinder.UI
{
    [Autoload(Side = ModSide.Client)]
    public class FindItemUiSystem : ModSystem
    {
        private static BossRushSystem BossRushSystem => ModContent.GetInstance<BossRushSystem>();
        internal BossRushProgressState bossRushProgressState;
        private UserInterface _bossRushProgressState;

        public override void Load()
        {
            bossRushProgressState = new BossRushProgressState();
            bossRushProgressState.Activate();
            _bossRushProgressState = new UserInterface();
            _bossRushProgressState.SetState(bossRushProgressState);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            _bossRushProgressState?.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer =>
                layer.Name.Equals("Vanilla: Hide UI Toggle")
            );
            if (mouseTextIndex != -1)
            {
                if (!BossRushSystem.IsBossRushMode)
                {
                    return;
                }
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "BossRush: A mod adds a boss rush",
                        delegate
                        {
                            _bossRushProgressState.Draw(Main.spriteBatch, new GameTime());
                            return true;
                        },
                        InterfaceScaleType.UI
                    )
                );
            }
        }
    }
}
