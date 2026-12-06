using BossRush.Systems;
using Luminance.Core.Cutscenes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;


namespace BossRush.VanillaTweaks;

public class BossRushPlayer : ModPlayer
{
    // the previous position of the player before it waas teleported to the WOF
    public Vector2 previousPos;
    private bool diedDuringBossRush;
    
    public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
    {
        BossRushSystem bossRushSystem = ModContent.GetInstance<BossRushSystem>();
        if (!bossRushSystem.IsBossRushMode)
        {
            
            return;
        }
        foreach (Player p in bossRushSystem.Players)
        {
                p.KillMe(PlayerDeathReason.ByCustomReason(Language
                                .GetText("Mods.BossRush.Misc.Seizure")
                                .WithFormatArgs(p.name)
                                .ToNetworkText()), double.MaxValue, 1);
                    
        }
        diedDuringBossRush = true;
        Player.respawnTimer = 1;
        bossRushSystem.EndBossRush(false);
        
    }



    public override void OnRespawn()
    {
        BossRushSystem bossRushSystem = ModContent.GetInstance<BossRushSystem>();
        
        bool shouldPlayReviveSound = diedDuringBossRush && !bossRushSystem.IsBossRushMode;
        if (shouldPlayReviveSound && !Main.dedServ && Main.myPlayer == Player.whoAmI)
        {
            bossRushSystem.BeginFlashbang();
        }
        diedDuringBossRush = false;

    }

    public override void PostUpdate()
    {
        if (ModContent.GetInstance<BossRushSystem>().IsBossRushMode)
        {
            Player.ZoneCrimson = true;
            Player.ZoneCorrupt = true;
        }
    }
}