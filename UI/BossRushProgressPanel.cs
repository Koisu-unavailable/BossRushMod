using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;

namespace BossRush.UI;



public class BossRushProgressPanel : UIPanel
{
    private UIProgressBar progressBar;
    private float progress = 0;
    private UIText percent;
    public override void OnInitialize()
    {
        base.OnInitialize();
        progressBar = new()
        {
            HAlign = 0.5f,
            VAlign = 0.5f,
        };
        progressBar.Width.Set(0, 0.8f);
        progressBar.Height.Set(0, 0.4f);
        Append(progressBar);
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (gameTime.TotalGameTime.Ticks % 60 == 0)
        {
            progress += 0.1f;
            progressBar.SetProgress(progress);
        }
        Recalculate();
    }
}