using System;
using BossRush.Systems;
using Terraria;
using Terraria.ModLoader;

namespace BossRush.SceneEffects;
public class BossRushSceneEffect : ModSceneEffect
{
    private static BossRushSystem BossRushSystem => ModContent.GetInstance<BossRushSystem>();
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

    public override void Load()
    {
        base.Load();
        MusicLoader.AddMusic(ModContent.GetInstance<BossRush>(), "Assets/Sound/BAKA");
        MusicLoader.AddMusic(ModContent.GetInstance<BossRush>(), "Assets/Sound/freedomDive");
        MusicLoader.AddMusic(ModContent.GetInstance<BossRush>(), "Assets/Sound/blueZenith");
        MusicLoader.AddMusic(ModContent.GetInstance<BossRush>(), "Assets/Sound/ascensionToHeaven");
    }
    public override int Music => MusicLoader.GetMusicSlot(Mod, GetMusic());
    public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<BossRushBackGroundStyle>();

    public override bool IsSceneEffectActive(Player player)
    {
        return BossRushSystem.Fighting;
    }
    static private string GetMusic()
    {
        return BossRushSystem.Phase switch {
            BossRushPhase.Prehardmode => "Assets/Sound/freedomDive",
            BossRushPhase.Hardmode => "Assets/Sound/blueZenith",
            BossRushPhase.PostPlantera => "Assets/Sound/ascensionToHeaven",
            // _ => throw new Exception("Cant get boss rush music when boss rush isnt active") // shouldnet happen
            _ => "Assets/Sound/freedomDive" // shouldnet happen
        };
    }
}
