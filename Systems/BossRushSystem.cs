using System;
using System.Linq;
using Luminance.Core.Cutscenes;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using Terraria.Chat;
using Terraria.Localization;
using BossRush.Cutscenes;
using BossRush.VanillaTweaks.Bosses;
using System.IO;
using Terraria.ModLoader.IO;
using MonoMod.Utils;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using System.ComponentModel;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BossRush.Systems
{
    public class BossRushSystem : ModSystem
    {
        public static BossRushSystem Instance => ModContent.GetInstance<BossRushSystem>();
        public BossRushPhase Phase { get; private set; }
        private static readonly long[] preharmodeBosses =
        {
            NPCID.KingSlime,
            NPCID.EyeofCthulhu,
            NPCID.Deerclops,
            NPCID.QueenBee,
            NPCID.BrainofCthulhu,
            NPCID.EaterofWorldsHead,
            NPCID.SkeletronHead,
            NPCID.WallofFlesh,
        };
        private static readonly long[] hardmodeBosses =
        {
            NPCID.QueenSlimeBoss,
            NPCID.TheDestroyer,
            NPCID.SkeletronPrime,
            NPCID.Retinazer,
            NPCID.Spazmatism,
            NPCID.Plantera,
            NPCID.Golem,
            NPCID.HallowBoss, // empress of light
            NPCID.DukeFishron,
            NPCID.CultistBoss,
            NPCID.MoonLordCore
        };
        // the lion will concern himself with balancing later
        public readonly Boss[] allBosses =
        [
            new Boss(){Type = NPCID.KingSlime, Health = 10000, Damage = 300, extraEnemiesToBuff = [NPCID.SlimeSpiked, NPCID.BlueSlime]},
            new Boss(){Type = NPCID.EyeofCthulhu, Health = 15000, Damage = 100, PostAI = BossRushModeBoss.EocPostAI, extraEnemiesToBuff = [NPCID.ServantofCthulhu]},
            new Boss(){Type = NPCID.Deerclops, healthMult = 3, DamageMult = 5,
                extraProjectilesToBuff = [ProjectileID.DeerclopsIceSpike, ProjectileID.DeerclopsRangedProjectile, ProjectileID.InsanityShadowHostile]},
            new Boss(){Type = NPCID.QueenBee, healthMult = 5, DamageMult = 2, extraProjectilesToBuff = [ProjectileID.QueenBeeStinger], extraEnemiesToBuff = [NPCID.Bee]},
            new Boss(){Type = NPCID.BrainofCthulhu, healthMult = 10, DamageMult = 3, extraEnemiesToBuff = [NPCID.Creeper]},
            new Boss(){Type = NPCID.EaterofWorldsHead, healthMult = 20, DamageMult = 4,
                extraEnemiesToBuff = [NPCID.EaterofSouls, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail, NPCID.VileSpit]},
            new Boss(){Type = NPCID.SkeletronHead, healthMult = 9, DamageMult = 3,
            extraEnemiesToBuff = [NPCID.DarkCaster, NPCID.SkeletronHand],
            extraProjectilesToBuff = [ProjectileID.Skull]},
            new Boss(){Type = NPCID.WallofFlesh, healthMult = 10, DamageMult = 3,
            extraEnemiesToBuff = [NPCID.TheHungry, NPCID.TheHungryII, NPCID.FireImp, NPCID.BurningSphere, NPCID.LeechBody, NPCID.LeechHead, NPCID.LeechTail],
            extraProjectilesToBuff = [ProjectileID.EyeBeam], PostAI = BossRushModeBoss.WofPostAI, OnKill = BossRushModeBoss.OnWOFKill},
            new Boss(){Type = NPCID.QueenSlimeBoss, healthMult = 7, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.QueenSlimeMinionBlue, NPCID.QueenSlimeMinionPink, NPCID.QueenSlimeMinionPurple],
            extraProjectilesToBuff = [ProjectileID.QueenSlimeMinionBlueSpike, ProjectileID.QueenSlimeMinionPinkBall, ProjectileID.QueenSlimeSmash]},
            new Boss(){Type = NPCID.TheDestroyer, healthMult = 6, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.TheDestroyerBody, NPCID.TheDestroyerTail, NPCID.Probe],
            extraProjectilesToBuff = [ProjectileID.DeathLaser, ProjectileID.PinkLaser]},
            new Boss(){Type = NPCID.SkeletronPrime, healthMult = 6, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.PrimeCannon, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PrimeLaser],
            extraProjectilesToBuff = [ProjectileID.BombSkeletronPrime, ProjectileID.DeathLaser]},
            new Boss(){Type = NPCID.Retinazer, healthMult = 6, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.Spazmatism],
            extraProjectilesToBuff = [ProjectileID.EyeLaser, ProjectileID.CursedFlameHostile, ProjectileID.DeathLaser, ProjectileID.EyeFire]},
            new Boss(){Type = NPCID.Plantera, healthMult = 4, DamageMult = 1,
            extraEnemiesToBuff = [NPCID.PlanterasHook, NPCID.PlanterasTentacle, NPCID.Spore],
            extraProjectilesToBuff = [ProjectileID.Seed, ProjectileID.PoisonSeedPlantera, ProjectileID.ThornBall]},
            new Boss(){Type = NPCID.Golem, healthMult = 3, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.GolemFistLeft, NPCID.GolemFistRight],
            extraProjectilesToBuff = [ProjectileID.Fireball, ProjectileID.EyeBeam, ProjectileID.GolemFist]},
            new Boss(){Type = NPCID.HallowBoss, healthMult = 3, DamageMult = 2,
            extraProjectilesToBuff = [ProjectileID.HallowBossRainbowStreak, ProjectileID.FairyQueenSunDance, ProjectileID.HallowBossLastingRainbow, ProjectileID.FairyQueenLance]},
            new Boss(){Type = NPCID.DukeFishron, healthMult = 1, DamageMult = 1,
            extraEnemiesToBuff = [NPCID.Sharkron, NPCID.Sharkron2],
            extraProjectilesToBuff = [ProjectileID.Bubble, ProjectileID.Sharknado, ProjectileID.Cthulunado, ProjectileID.SharknadoBolt]},
            new Boss(){Type = NPCID.CultistBoss, healthMult = 2, DamageMult = 2,
            extraEnemiesToBuff = [NPCID.CultistBossClone, NPCID.AncientCultistSquidhead, NPCID.AncientDoom,
                NPCID.CultistDragonHead, NPCID.CultistDragonBody1, NPCID.CultistDragonBody2,
                NPCID.CultistDragonBody3, NPCID.CultistDragonBody4, NPCID.CultistDragonTail],
            extraProjectilesToBuff = [ProjectileID.CultistBossFireBall, ProjectileID.CultistBossFireBallClone,
                ProjectileID.CultistBossIceMist, ProjectileID.CultistBossLightningOrb,
                ProjectileID.CultistBossLightningOrbArc, ProjectileID.CultistRitual,
                466, ProjectileID.AncientDoomProjectile]},
            new Boss(){Type = NPCID.MoonLordCore, healthMult = 2, DamageMult = 1,
            extraEnemiesToBuff = [NPCID.MoonLordHead, NPCID.MoonLordHand, NPCID.MoonLordFreeEye, NPCID.MoonLordLeechBlob],
            extraProjectilesToBuff = [ProjectileID.PhantasmalSphere, ProjectileID.PhantasmalEye,
                ProjectileID.PhantasmalBolt, ProjectileID.PhantasmalDeathray, ProjectileID.MoonLeech,
                ProjectileID.MoonBoulder]}
        ];
        public bool IsBossRushMode { get; private set; } = false;
        public long currentBossIndex { get; private set; } = 0;

        // guard against concurrent/rapid summoning calls which can skip or block bosses
        private bool isSummoning = false;
        public Player[] Players { get; private set; } = [];
        public bool Fighting => Phase != BossRushPhase.Intro && Phase != BossRushPhase.None;

        public Boss CurrentBoss => allBosses[currentBossIndex];

        // timer in frames for how long to wait to end boss rush when no bosses are alive
        private const int DEACTIVATIONTIME = 10;
        private int deactivateTimer = 0;

        private const int FLASHBANGDURATION = 60; // half a second

        private int flashbangTimer = 0;
        private bool flashbangActive = false;
        private SoundStyle reviveSFX;

        // npcs boss rush owns
        public List<int> bossRushNPCs = [];
        public Cutscene Intro { get; private set; }

        private WorldState? prevWorldState = null;
        // stored in BossRushSystem so they can be edited in game with dragon lens
        #region Boss Difficulty Modifiers
        public static float eocSpeedMultiplier = 1.5f;
        public static float eocMaxSpeed = 18f; // I calcuated this to be around the max speed
        public static float eocMaxDistance = 30f * 16f; // 30 tiles converted to screen coordinates
        public static float WOFSpeedMultiplier = 2f;
        public static float WOFMaxSpeed = 10; // calculated heuristically
        #endregion

        public override void NetSend(BinaryWriter writer)
        {
            writer.WriteFlags(Main.getGoodWorld, IsBossRushMode, isSummoning);
            writer.Write7BitEncodedInt((int)currentBossIndex);
            writer.Write7BitEncodedInt((int)Phase);
            List<int> playerIndexs = Players.ToList().ConvertAll(p => p.whoAmI);
            writer.WriteNullTerminatedString(Utils.EncodeIntArrayAsStr([.. playerIndexs]));
            writer.Write7BitEncodedInt(deactivateTimer);
        }

        public override void NetReceive(BinaryReader reader)
        {

            reader.ReadFlags(out Main.getGoodWorld, out bool active, out isSummoning);
            IsBossRushMode = active;
            currentBossIndex = reader.Read7BitEncodedInt();
            Phase = (BossRushPhase)reader.Read7BitEncodedInt();
            string players_arr = reader.ReadNullTerminatedString();
            Players = Utils.DecodeStrAsIntArr(players_arr).ConvertAll(i => Main.player[i]).ToArray();
            deactivateTimer = reader.Read7BitEncodedInt();

        }
        public void Reset()
        {
            if (prevWorldState != null)
                RestoreWorldState(prevWorldState);
            prevWorldState = null;
            Players = [];
            IsBossRushMode = false;
            currentBossIndex = 0;
            Phase = BossRushPhase.None;
            isSummoning = false;
            deactivateTimer = 0;
            flashbangTimer = 0;
            flashbangActive = false;

        }

        public override void Load()
        {
            reviveSFX = new SoundStyle("BossRush/Assets/Sound/revive", SoundType.Sound);
        }

        public void BeginFlashbang()
        {
            if (ModContent.GetInstance<SpecialFXConfig>().EnableFlashBang)
            {
                flashbangActive = true;
            }

        }
        public void StartBossRush(Player summoner)
        {
            if (IsBossRushMode || Phase == BossRushPhase.Intro)
            {
                BossRush.logger.Fatal("Tried to start boss rush when boss rush was active");
                return;
            }
            BossRush.logger.Info("Starting Boss Rush");
            if (NPC.AnyDanger())
            {
                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    Main.NewText(Language.GetText("Mods.BossRush.Misc.TooDangerous"), new Color(255, 240, 20));
                }
                else if (Main.dedServ)
                {
                    ChatHelper.BroadcastChatMessage(Language.GetText("Mods.BossRush.Misc.TooDangerous").ToNetworkText(), new Color(255, 240, 20));
                }
                return;
            }
            Phase = BossRushPhase.Intro;
            Players = Main.player
                .Where(p => p.active && p.position.Distance(summoner.position) < 500)
                .ToArray();

            if (Players.Length == 0)
            {
                Players = [summoner];
            }

            IsBossRushMode = true;
            DoIntro();
        }
        public void DoIntro()
        {
            Intro = new BossRushIntro();
            CutsceneManager.QueueCutscene(Intro);
        }

        public static float BezierOpacity(float progress)
        {
            progress = Math.Clamp(progress, 0f, 1f);

            float t = progress;

            for (int i = 0; i < 10; i++)
            {
                float u = 1f - t;

                // Cubic Bezier X coordinate
                float x =
                    3f * u * u * t * 0.96f +
                    3f * u * t * t * 0.69f +
                    t * t * t;

                // Derivative of X
                float dx =
                    3f * u * u * 0.96f +
                    6f * u * t * (0.69f - 0.96f) +
                    3f * t * t * (1f - 0.69f);

                if (MathF.Abs(dx) < 0.00001f)
                    break;

                t -= (x - progress) / dx;
                t = Math.Clamp(t, 0f, 1f);
            }

            float uFinal = 1f - t;

            // Cubic Bezier Y coordinate
            return Math.Clamp(
                3f * uFinal * uFinal * t * -0.06f +
                3f * uFinal * t * t * 0.90f +
                t * t * t, 0f, 1f);
        }
        public override void PostUpdateEverything()
        {
            if (!Main.dedServ && flashbangActive)
            {
                if (flashbangTimer == 0)
                {
                    SoundEngine.PlaySound(reviveSFX);
                    BossRush.logger.Info("Revive sound effect played");
                }
                if (flashbangTimer > FLASHBANGDURATION)
                {
                    Filters.Scene["BossRush:Flashbang"].Deactivate();
                    flashbangTimer = 0;
                    flashbangActive = false;
                    return;
                }
                float opacity = 1f;
                if (!Filters.Scene["BossRush:Flashbang"].IsActive())
                {
                    Filters.Scene.Activate("BossRush:Flashbang")
                        .GetShader()
                        .UseColor(Color.White)
                        .UseOpacity(Math.Clamp(opacity, 0f, 1f)).UseGlobalOpacity(1f);

                }
                else
                {
                    Filters.Scene["BossRush:Flashbang"]
                        .GetShader()
                        .UseColor(Color.White)
                        .UseOpacity(Math.Clamp(opacity, 0f, 1f)).UseGlobalOpacity(1f);
                }
                flashbangTimer++;
            }



            if (!Fighting)
            {
                return;
            }
            else
            {
                Main.dayTime = false;
                Main.time = Main.nightLength - 1;
                if (!NPC.AnyNPCs((int)CurrentBoss.Type))
                {
                    if (deactivateTimer < DEACTIVATIONTIME)
                    {
                        deactivateTimer++;
                        return;
                    }
                    // KILL EVERYONE, RUSH OVER
                    foreach (Player p in Players)
                    {
                        p.KillMe(PlayerDeathReason.ByCustomReason(Language
                                .GetText("Mods.BossRush.Misc.Seizure")
                                .WithFormatArgs(p.name)
                                .ToNetworkText()), double.MaxValue, 1);
                    }
                }
            }
        }

        public void StartFight()
        {
            if (!IsBossRushMode || Fighting)
            {
                BossRush.logger.Info("tried to start bossrush while already fighting, ignoring");
                return;
            }
            BossRush.logger.Info("Starting Boss Rush fight mode");
            Phase = BossRushPhase.Prehardmode;

            prevWorldState = SaveWorldState();
            Main.GameMode = GameModeID.Master;
            Main.getGoodWorld = true;
            if (Main.dedServ)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
            currentBossIndex = -1;
            SummonNextBoss();
        }

        public void EndBossRush(bool success)
        {
            // give them a buff or smth
            Main.NewText("The hallucinations disisspate");
            if (success)
            {
                Main.NewText("You Won!");
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }
            foreach (int npc in bossRushNPCs)
            {
                Main.npc[npc].active = false;
                Main.npc[npc].netUpdate = true;
            }
            Reset();
            NetMessage.SendData(MessageID.WorldData);
        }
        public override void OnWorldUnload()
        {
            Reset();
        }
        public bool HasCurrentBossAlive()
        {
            if (!IsBossRushMode || currentBossIndex < 0 || currentBossIndex >= allBosses.Length)
            {
                return false;
            }

            long bossType = allBosses[currentBossIndex];
            bool bossAlive = Main.npc.Any(n => n.active && n.life > 0 && n.type == bossType);

            if (bossType == NPCID.Retinazer)
            {
                bossAlive |= Main.npc.Any(n => n.active && n.life > 0 && n.type == NPCID.Spazmatism);
            }
            else if (bossType == NPCID.EaterofWorldsHead)
            {
                bossAlive |= Main.npc.Any(n => n.active && n.life > 0 && (n.type == NPCID.EaterofWorldsHead || n.type == NPCID.EaterofWorldsBody || n.type == NPCID.EaterofWorldsTail));
            }

            return bossAlive;
        }

        public void SummonNextBoss()
        {
            if (!IsBossRushMode || isSummoning)
                return;

            isSummoning = true;
            if (++currentBossIndex >= allBosses.Length)
            {
                EndBossRush(true);
                isSummoning = false;
                return;
            }

            if (!SummonBoss(allBosses[currentBossIndex]))
            {
                currentBossIndex--;
                isSummoning = false;
                return;
            }

            if (allBosses[currentBossIndex] == NPCID.Retinazer)
            {
                SummonBoss(NPCID.Spazmatism);
            }
            isSummoning = false;
            if (Main.dedServ)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }
        private int SpawnBossNearPlayer(Player chosenPlayer, int bossType)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                BossRush.logger.Debug("Not spawningboss near player because multiplayer");
                return 0;
            }
            if (Main.dedServ)
            {
                BossRush.logger.Debug("Spawningboss near player on dedserv");
                BossRush.logger.Debug($"Boss rush is active : {IsBossRushMode}");
            }
            int spawnX = (int)(chosenPlayer.position.X + Main.rand.Next(-300, 301) + 150);
            int spawnY = (int)(chosenPlayer.position.Y - 600f);
            if (bossType == NPCID.WallofFlesh)
            {
                spawnX = (int)chosenPlayer.position.X;
                spawnY = (Main.UnderworldLayer + 40) * 16; // spawn where the underworld is usually opened up
            }

            int spawnedIndex = NPC.NewNPC(new EntitySource_BossSpawn(chosenPlayer), spawnX, spawnY, bossType, 1);
            if (Main.dedServ)
            {
                NetMessage.SendData(MessageID.SyncNPC);
            }

            BossRush.logger.Debug($"SummonBoss: NewNPC returned index={spawnedIndex} for bossID={bossType}");

            if (spawnedIndex < 0)
            {
                BossRush.logger.Debug($"SummonBoss: failed to create boss {bossType} near player {chosenPlayer.whoAmI}");
                return -1;
            }

            NPC spawnedBoss = Main.npc[spawnedIndex];
            if (!spawnedBoss.active || spawnedBoss.type != bossType)
            {
                BossRush.logger.Debug($"SummonBoss: created NPC index={spawnedIndex}, but it was not active or had the wrong type for boss {bossType}");
                return -1;
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText(Language.GetTextValue("Announcement.HasAwoken", spawnedBoss.TypeName), new Color(175, 75, 255));
            }
            else if (Main.dedServ)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", [spawnedBoss.GetTypeNetName()]), new Color(175, 75, 255));

            }
            return spawnedIndex;
        }

        private bool SummonBoss(long bossID)
        {
            switch (bossID)
            {
                case NPCID.QueenSlimeBoss:
                    Phase = BossRushPhase.Hardmode;
                    break;
                case NPCID.Plantera:
                    Phase = BossRushPhase.PostPlantera;
                    break;
                default:
                    break;
            }
            BossRush.logger.Debug($"SummonBoss: requested bossID={bossID}");
            SoundEngine.PlaySound(SoundID.Roar);

            if (Players == null || Players.Length == 0)
            {
                BossRush.logger.Debug($"SummonBoss: no available players to spawn boss {bossID}");
                return false;
            }

            Player chosenPlayer = Players[Random.Shared.Next(Players.Length)];
            BossRush.logger.Debug($"SummonBoss: chosenPlayer whoAmI={chosenPlayer.whoAmI} at position={chosenPlayer.position}");

            if (!chosenPlayer.active || chosenPlayer.dead)
            {
                BossRush.logger.Debug($"SummonBoss: invalid chosen player {chosenPlayer.whoAmI} for boss {bossID}; picking another player");
                chosenPlayer = Players.FirstOrDefault(player => player.active && !player.dead) ?? chosenPlayer;
            }

            return SpawnBossNearPlayer(chosenPlayer, (int)bossID) >= 0;
        }
        private WorldState SaveWorldState()
        {
            return new WorldState(Main.getGoodWorld, Main.time, Main.dayTime, Main.GameMode);
        }
        private void RestoreWorldState(WorldState state)
        {
            Main.getGoodWorld = state.goodWorld;
            Main.time = state.time;
            Main.dayTime = state.daytime;
            Main.GameMode = state.gameMode;
        }





    }
    public enum BossRushPhase
    {
        None,
        Intro,
        Prehardmode,
        Hardmode,
        PostPlantera,


    }
    record WorldState(bool goodWorld, double time, bool daytime, int gameMode);
}

