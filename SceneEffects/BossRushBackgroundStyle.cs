using BossRush.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace BossRush.SceneEffects;
public sealed class BossRushBackGroundStyle : ModSurfaceBackgroundStyle
{
    private Asset<Effect> colourEffect;
    private ManagedRenderTarget blackBackground;
    private SpriteBatch targetBatch;

    public override void ModifyFarFades(float[] fades, float transitionSpeed)
    {
        // The opaque close-background pass covers the full view while this style is active.
    }

    public override void Load()
    {
        base.Load();

        colourEffect = Mod.Assets.Request<Effect>("Assets/Shaders/Colour");
        blackBackground = new ManagedRenderTarget(true, (width, height) =>
            new RenderTarget2D(Main.instance.GraphicsDevice, width, height));

        RenderTargetManager.RenderTargetUpdateLoopEvent += UpdateBlackBackground;
    }

    public override void Unload()
    {
        RenderTargetManager.RenderTargetUpdateLoopEvent -= UpdateBlackBackground;

        targetBatch?.Dispose();
        targetBatch = null;
        blackBackground = null;
        colourEffect = null;

        base.Unload();
    }

    private void UpdateBlackBackground()
    {
        if (blackBackground?.Target == null)
            return;
        BossRushSystem bossRush = BossRushSystem.Instance;
        if (bossRush == null || !bossRush.Fighting)
        {
            return;
        }

        GraphicsDevice gd = Main.instance.GraphicsDevice;
        RenderTargetBinding[] previousTargets = gd.GetRenderTargets();
        targetBatch ??= new SpriteBatch(gd);

        try
        {
            RenderTarget2D destination = blackBackground.Target;
            gd.SetRenderTarget(destination);
            gd.Clear(Color.Transparent);

            colourEffect.Value.Parameters["uColor"].SetValue(Vector3.Zero);
            colourEffect.Value.Parameters["uOpacity"].SetValue(1f);

            targetBatch.Begin(
                SpriteSortMode.Immediate,
                BlendState.Opaque,
                Main.DefaultSamplerState,
                DepthStencilState.None,
                RasterizerState.CullNone,
                colourEffect.Value
            );
            targetBatch.Draw(TextureAssets.MagicPixel.Value, destination.Bounds, Color.White);
            targetBatch.End();
        }
        finally
        {
            gd.SetRenderTargets(previousTargets);
        }
    }

    public override bool PreDrawCloseBackground(SpriteBatch spriteBatch)
    {
        BossRushSystem bossRush = BossRushSystem.Instance;
        if (bossRush == null || !bossRush.Fighting || blackBackground?.Target == null)
            return true;
        
        spriteBatch.Draw(
            blackBackground,
            new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
            Color.White
        );

        // The opaque black texture replaces the entire visible background.
        return false;
    }
}
