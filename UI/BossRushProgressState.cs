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
            bossRushProgressPanel.Width.Set(204f, 0f);
            bossRushProgressPanel.Height.Set(73f, 0f);
            bossRushProgressPanel.HAlign = 1f;
            bossRushProgressPanel.VAlign = 1f;
            bossRushProgressPanel.Left.Set(-12f, 0f);
            bossRushProgressPanel.Top.Set(-12f, 0f);
            Append(bossRushProgressPanel);
        }
    }
}
