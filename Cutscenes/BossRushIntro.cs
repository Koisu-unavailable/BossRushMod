using System;
using BossRush.Systems;
using Luminance.Core.Cutscenes;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace BossRush.Cutscenes;

public class BossRushIntro : Cutscene
{
    public override int CutsceneLength => 60 * 10;
    private ManagedScreenFilter blinkShader;
    private SoundStyle alert;
    public override void Load()
    {
        base.Load();
        if (!Main.dedServ)
        {

            // alert = new SoundStyle("BossRush/Assets/Sound/Alert") {Volume = 2 };
        }

    }
    public override void OnBegin()
    {
        Main.NewText(Language.GetText("Mods.BossRush.Misc.Dizzy").ToString(), new Color(175, 75, 255));
        var bossRushMod = ModContent.GetInstance<BossRush>();
        // var shader = bossRushMod.Assets.Request<Effect>("Assets/Shaders/AutoloadedEffects/Filters/blink");
        // if (shader == null)
        // {
        //     Main.NewText("JKSSKJJKkkdakdsakdsksdksdkkkk");
        // }
        // ShaderManager.SetFilter("blink", new Ref<Effect>(shader.Value));
        // if (!ShaderManager.TryGetFilter("blink", out blinkShader))
        // {
        //     Main.NewText("Could not register the blink filter");
        //     return;
        // }

        // blinkShader.TrySetParameter("colour", new Vector4(1, 0.5f, 1, 1));
        if (!Main.dedServ)
        {
            var filter = Filters.Scene["BossRush:Glitch"];
            Filters.Scene.Activate("BossRush:Glitch");
            Main.NewText("SGHAHDHHD");
            Main.NewText(24f * ((float)Timer / CutsceneLength));
            filter.GetShader().UseIntensity(24f * ((float)Timer / CutsceneLength));

        }
    }
    override public void Update()
    {
        var filter = Filters.Scene["BossRush:Glitch"];
        filter.GetShader().UseGlobalOpacity(1f);
        filter.GetShader().UseTargetPosition(new Vector2(5f, 200f));

    }
    public override void OnEnd()
    {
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
        if (!Main.dedServ)
        {
            Filters.Scene["BossRush:Flashbang"].Deactivate();
            Filters.Scene["BossRush:Glitch"].Deactivate();
        }
        // blinkShader?.Deactivate();
        // SoundEngine.PlaySound(alert);
    }
}
