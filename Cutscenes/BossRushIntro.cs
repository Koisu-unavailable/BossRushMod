using BossRush.Systems;
using Luminance.Core.Cutscenes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace BossRush.Cutscenes;

public class BossRushIntro : Cutscene
{
    private const int TicksPerSecond = 60;
    private const float GlitchBandHeight = 350f;
    private const int MinimumGlitchIntervalSeconds = 10;
    private const int MaximumGlitchIntervalSeconds = 30;
    private const int MinimumFlashDurationSeconds = 1;
    private const int MaximumFlashDurationSeconds = 5;
    private const float MinimumDisplacement = 1f;
    private const float MaximumDisplacement = 5f;

    public override int CutsceneLength => 60 * 60;

    private int nextGlitchStart;
    private int glitchEnd;

    public override void OnBegin()
    {
        Main.NewText(Language.GetText("Mods.BossRush.Misc.Dizzy").ToString(), new Color(175, 75, 255));

        nextGlitchStart = 0;
        glitchEnd = Main.rand.Next(
            TicksPerSecond * MinimumFlashDurationSeconds,
            TicksPerSecond * MaximumFlashDurationSeconds + 1);
    }

    public override void Update()
    {
        if (Main.dedServ)
            return;
        if (!BossRushSystem.Instance.IsBossRushMode)
        {
            EndAbruptly = true;

        }
        // After each flash, wait a random 10–30 seconds before the next one.
        if (Timer >= glitchEnd && Timer >= nextGlitchStart)
        {
            nextGlitchStart = glitchEnd + Main.rand.Next(
                TicksPerSecond * MinimumGlitchIntervalSeconds,
                TicksPerSecond * MaximumGlitchIntervalSeconds + 1);
            glitchEnd = nextGlitchStart + Main.rand.Next(
                TicksPerSecond * MinimumFlashDurationSeconds,
                TicksPerSecond * MaximumFlashDurationSeconds + 1);
        }

        // Hold the last flash for up to five seconds so it peaks as the rush starts.
        bool glitchActive = Timer >= nextGlitchStart && Timer < glitchEnd
            || Timer >= CutsceneLength - TicksPerSecond * MaximumFlashDurationSeconds;

        if (!glitchActive)
        {
            if (Filters.Scene["BossRush:Glitch"].IsActive())
                Filters.Scene["BossRush:Glitch"].Deactivate();
            return;
        }

        if (!Filters.Scene["BossRush:Glitch"].IsActive())
            Filters.Scene.Activate("BossRush:Glitch");

        float progress = MathHelper.Clamp((float)Timer / CutsceneLength, 0f, 1f);
        float displacement = MathHelper.Lerp(MinimumDisplacement, MaximumDisplacement, progress);
        Filters.Scene["BossRush:Glitch"].GetShader()
            .UseGlobalOpacity(1f)
            .UseTargetPosition(new Vector2(displacement, GlitchBandHeight));
        
    }

    public override void OnEnd()
    {
        BossRush.logger.Debug("Ending boss rush intro cutscene");
        if (!Main.dedServ)
        {
            Filters.Scene["BossRush:Glitch"].Deactivate();
        }
        if (Main.netMode != NetmodeID.SinglePlayer)
        {
            ModPacket bossRushPacket = ModContent.GetInstance<BossRush>().GetPacket();
            bossRushPacket.Write("summon");
            bossRushPacket.Send();
        }
        else
        {
            ModContent.GetInstance<BossRushSystem>().StartFight();
        }

        
    }
}
