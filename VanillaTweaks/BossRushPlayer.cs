using System.IO;
using System.Linq;
using BossRush.Cutscenes;
using BossRush.Systems;
using Luminance.Core.Cutscenes;
using Microsoft.Xna.Framework;
using MonoMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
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

        if (!bossRushSystem.Players.Contains(Player))
        {
            return;
        }

        diedDuringBossRush = true;
        Player.respawnTimer = 1;

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }

        bool anotherActiveParticipantAlive = bossRushSystem.Players.Any(p =>
            p.active && p != Player && !p.dead);

        if (!anotherActiveParticipantAlive)
        {
            bossRushSystem.EndBossRush(false);
        }
        
    }



    public override void OnRespawn()
    {

        BossRushSystem bossRushSystem = ModContent.GetInstance<BossRushSystem>();
        
        bool shouldPlayReviveSound = diedDuringBossRush;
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
    public override void OnEnterWorld()
    {
        if (ModContent.GetInstance<SpecialFXConfig>().EnableFlashBang)
        { 
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // for some reason we have to do this
                ModPacket packet = Mod.GetPacket();
                packet.Write("photo");
            }
            Main.NewText("PHOTOSENSITIVTY WARNING: Some effects used in this mod may upset some players. They can be disabled in the mods config.", Color.Red);
        }
        
        
    }
}
