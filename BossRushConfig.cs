using System.ComponentModel;
using Terraria.ModLoader.Config;

public class BossRushConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("fight")]
    [DefaultValue(true)]
    public bool EnableBossAIModificationsDuringBossRush;
}
public class SpecialFXConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Epilepsy")]
    [DefaultValue(true)]
    public bool EnableFlashBang;
}