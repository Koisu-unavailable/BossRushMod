using System;
using BossRush.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace BossRush.UI;

public class BossRushProgressPanel : UIElement
{
    private UIText progressText;
    private BossRushProgressBar progressBar;

    public override void OnInitialize()
    {
        UIPanel header = new();
        header.SetPadding(0);
        header.BackgroundColor = new Color(57, 55, 91) * 0.94f;
        header.BorderColor = new Color(25, 24, 48);
        header.Width.Set(145f, 0f);
        header.Height.Set(28f, 0f);
        header.HAlign = 0.5f;
        Append(header);

        UIElement headerContent = new();
        headerContent.Width.Set(105f, 0f);
        headerContent.Height.Set(28f, 0f);
        headerContent.HAlign = 0.5f;
        header.Append(headerContent);

        UIImage skull = new(TextureAssets.Item[ItemID.Skull]);
        skull.Left.Set(0f, 0f);
        skull.Top.Set(3f, 0f);
        skull.Width.Set(20f, 0f);
        skull.Height.Set(20f, 0f);
        headerContent.Append(skull);

        UIText title = new("Boss Rush");
        title.Left.Set(25f, 0f);
        title.Top.Set(4f, 0f);
        headerContent.Append(title);

        UIPanel progressSection = new();
        progressSection.SetPadding(0);
        progressSection.BackgroundColor = new Color(57, 55, 91) * 0.94f;
        progressSection.BorderColor = new Color(25, 24, 48);
        progressSection.Width.Set(0f, 1f);
        progressSection.Height.Set(43f, 0f);
        progressSection.Top.Set(30f, 0f);
        Append(progressSection);

        progressText = new UIText("0/0", 0.75f, false)
        {
            HAlign = 0.5f
        };
        progressText.Top.Set(2f, 0f);
        progressSection.Append(progressText);

        progressBar = new BossRushProgressBar
        {
            HAlign = 0.5f
        };
        progressBar.Top.Set(22f, 0f);
        progressBar.Width.Set(-18f, 1f);
        progressBar.Height.Set(12f, 0f);
        progressSection.Append(progressBar);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        BossRushSystem bossRushSystem = ModContent.GetInstance<BossRushSystem>();
        int totalEncounters = bossRushSystem.allBosses.Length;
        int defeatedEncounters = bossRushSystem.IsBossRushMode
            ? (int)MathHelper.Clamp(bossRushSystem.currentBossIndex, 0L, totalEncounters)
            : 0;

        progressText.SetText($"{defeatedEncounters}/{totalEncounters}");
        progressBar.SetProgress(totalEncounters == 0
            ? 0f
            : defeatedEncounters / (float)totalEncounters);
    }
}

internal sealed class BossRushProgressBar : UIElement
{
    private float progress;

    public void SetProgress(float value)
    {
        progress = MathHelper.Clamp(value, 0f, 1f);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);

        Rectangle bounds = GetDimensions().ToRectangle();
        Texture2D pixel = TextureAssets.MagicPixel.Value;

        spriteBatch.Draw(pixel, bounds, Color.White);

        Rectangle interior = new(
            bounds.X + 2,
            bounds.Y + 2,
            Math.Max(0, bounds.Width - 4),
            Math.Max(0, bounds.Height - 4)
        );
        if (interior.Width == 0 || interior.Height == 0)
        {
            return;
        }

        spriteBatch.Draw(pixel, interior, Color.Black * 0.9f);

        int fillWidth = (int)(interior.Width * progress);
        if (fillWidth > 0)
        {
            Rectangle fill = new(interior.X, interior.Y, fillWidth, interior.Height);
            spriteBatch.Draw(pixel, fill, Color.Yellow);
        }
    }
}
