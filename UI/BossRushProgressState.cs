using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace BossRush.UI
{
    public class BossRushProgressState : UIState
    {
        
        
        private BossRushProgressPanel bossRushProgressPanel;

        public override void OnInitialize()
        {
            bossRushProgressPanel = new();

            bossRushProgressPanel.SetPadding(0);
            bossRushProgressPanel.Width.Set(100f, 0);
            bossRushProgressPanel.Height.Set(20f, 0);
            bossRushProgressPanel.HAlign = 0.9f;
            bossRushProgressPanel.VAlign = 0.9f;
            Append(bossRushProgressPanel);
        }
    }
}
