using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

public class BossRushConfig : ModConfig
{
    public static BossRushConfig Instance => ModContent.GetInstance<BossRushConfig>();
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("fight")]
    [DefaultValue(true)]
    public bool EnableBossAIModificationsDuringBossRush;

    [Header("intro")]
    [DefaultValue(false)]
    public bool ShortIntroCutscene;
}
public class SpecialFXConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Epilepsy")]
    [DefaultValue(true)]
    public bool EnableFlashBang;
}