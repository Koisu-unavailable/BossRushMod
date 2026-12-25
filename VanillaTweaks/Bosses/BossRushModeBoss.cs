using System;
using System.IO;
using System.Linq;
using BossRush.Systems;
using Microsoft.Xna.Framework;
using Mono.CompilerServices.SymbolWriter;
using Steamworks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;


namespace BossRush.VanillaTweaks.Bosses
{
    public class BossRushModeBoss : GlobalNPC
    {

        private BossRushSystem BossRushSystem => ModContent.GetInstance<BossRushSystem>();
        public override bool InstancePerEntity => true;
        private Vector2 lastPosition;
        private bool hasLastPosition;
        public bool hasWOFTeleported = false;
        const int WOFTELEPORTSTYLE = TeleportationStyleID.RecallPotion;

        public override void SetDefaults(NPC npc)
        {
            if (BossRushSystem.IsBossRushMode)
            {
                if (npc.type == BossRushSystem.CurrentBoss)
                {
                    npc.lifeMax = BossRushSystem.CurrentBoss.Health ?? npc.lifeMax;
                    npc.lifeMax *= BossRushSystem.CurrentBoss.healthMult ?? 1;
                    npc.damage = BossRushSystem.CurrentBoss.Damage ?? npc.damage;
                    npc.damage *= BossRushSystem.CurrentBoss.DamageMult ?? 1;
                }
                if (BossRushSystem.CurrentBoss.extraEnemiesToBuff == null) { return; }
                if (BossRushSystem.CurrentBoss.extraEnemiesToBuff.Contains(npc.type))
                {
                    npc.lifeMax *= BossRushSystem.CurrentBoss.healthMult ?? 1;
                    npc.damage *= BossRushSystem.CurrentBoss.DamageMult ?? 1;
                }

            }
            npc.netUpdate = true;

        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(hasLastPosition);
            bitWriter.WriteBit(hasWOFTeleported);
            binaryWriter.WriteVector2(lastPosition);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            hasLastPosition = bitReader.ReadBit();
            hasWOFTeleported = bitReader.ReadBit();
            lastPosition = binaryReader.ReadVector2();

        }
        public override void PostAI(NPC npc)
        {
            if (BossRushSystem.IsBossRushMode)
            {
                if (!(BossRushSystem.CurrentBoss.PostAI == null) && npc.type == BossRushSystem.CurrentBoss.Type)
                {
                    bool modifyAi = ModContent.GetInstance<BossRushConfig>().EnableBossAIModificationsDuringBossRush;
                    if (!modifyAi && BossRushSystem.CurrentBoss != NPCID.WallofFlesh)
                    {
                        return;
                    }
                    BossRushSystem.CurrentBoss.PostAI(npc, this);
                    npc.netUpdate = true;
                }

            }
            
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (BossRushSystem.IsBossRushMode)
            {
                
                if (npc.type != BossRushSystem.CurrentBoss.Type
                && BossRushSystem.CurrentBoss.extraEnemiesToBuff != null && !BossRushSystem.CurrentBoss.extraEnemiesToBuff.Contains(npc.type))
                {
                    npc.active = false;
                    npc.netUpdate = true;
                }



                if (!(BossRushSystem.CurrentBoss.OnSpawn == null) && npc.type == BossRushSystem.CurrentBoss.Type)
                {
                    BossRushSystem.CurrentBoss.OnSpawn(npc, source);
                }
                BossRushSystem.bossRushNPCs.Add(npc.whoAmI);
            }
            npc.netUpdate = true;
        }
        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            base.ModifyHitPlayer(npc, target, ref modifiers);
            if (BossRushSystem.IsBossRushMode)
            {
                if (npc.type == NPCID.VileSpit) // idk about this bro
                {
                    modifiers.IncomingDamageMultiplier *= 10;
                }
            }
        }
        public static void WofPostAI(NPC npc, BossRushModeBoss bossRushModeBoss)
        {
            if (!bossRushModeBoss.hasWOFTeleported)
            {
                var bossRushSystem = ModContent.GetInstance<BossRushSystem>();
                var searchCenter = npc.Center;
                var searchArea = new Rectangle((int)searchCenter.X - 200, (int)searchCenter.Y, 400, 400);
                var tpPos = Utils.FindValidTpPos(searchArea, searchCenter, 6);
                foreach (Player p in bossRushSystem.Players)
                {
                    if (!p.active || !Utils.IsValidTeleportPosition(tpPos, p.Size))
                    {
                        Main.NewText("WOFPostAI: Couldn't find valid tpPos");
                        continue;
                    }

                    Main.NewText($"WOFPostAI: TPing player: {p.name} to {tpPos}");
                    p.GetModPlayer<BossRushPlayer>().previousPos = p.position;
                    // technically should be only run on the server but js in case
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        BossRush.logger.Info($"Teleport {p.name} to tpPos at {tpPos}");
                        NetMessage.SendData(MessageID.TeleportEntity);
                        WOFTeleport(p, tpPos, WOFTELEPORTSTYLE);


                        BossRush.logger.Info("Should have tped");
                    }
                    else
                    {
                        BossRush.logger.Info($"Asking server for teleport {p.name} to tpPos at {tpPos}");
                        AskServerForTp(tpPos, p.whoAmI);
                    }

                }
                bossRushModeBoss.hasWOFTeleported = true;

            }
            SpeedUpNPC(npc, BossRushSystem.WOFSpeedMultiplier, BossRushSystem.WOFMaxSpeed);
        }
        public static void OnWOFKill(NPC npc, BossRushModeBoss globalNPC)
        {
            var bossRushSystem = ModContent.GetInstance<BossRushSystem>();
            foreach (Player p in bossRushSystem.Players)
            {
                var tpPos = p.GetModPlayer<BossRushPlayer>().previousPos;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    BossRush.logger.Info($"Teleport {p.name} to tpPos at {tpPos}");
                    WOFTeleport(p, tpPos, WOFTELEPORTSTYLE);
                }
                else
                {
                    // this should never happen
                    BossRush.logger.Info($"Asking server for teleport {p.name} to tpPos at {tpPos}");
                    AskServerForTp(tpPos, p.whoAmI);
                }


            }
        }
        private static void WOFTeleport(Player p, Vector2 tpPos, int style)
        {
            p.Teleport(tpPos, style);
            if (Main.dedServ)
            {
                RemoteClient.CheckSection(p.whoAmI, p.Center);
                BossRush.logger.Info($"Section for {p.name} at {tpPos} is loaded");
            }
            NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, (float)p.whoAmI, p.position.X, p.position.Y, style, 0, 0);
        }
        private static void AskServerForTp(Vector2 tpPos, int whoAmI)
        {
            ModPacket bossRushPacket = ModContent.GetInstance<BossRush>().GetPacket();
            bossRushPacket.Write("WOFteleport");
            bossRushPacket.WriteVector2(tpPos);
            bossRushPacket.Write7BitEncodedInt(whoAmI);
            bossRushPacket.Send();
        }
        public static void EocPostAI(NPC npc, BossRushModeBoss globalNPC)
        {
            SpeedUpNPC(npc, BossRushSystem.eocSpeedMultiplier, BossRushSystem.eocMaxSpeed);

            // check not dashing
            if (npc.ai[1] == 0)
                ReverseIfTooFar(npc, BossRushSystem.eocMaxDistance, globalNPC);
            globalNPC.lastPosition = npc.position;
            globalNPC.hasLastPosition = true;
        }
        /// <summary>
        /// ai generated
        /// </summary>
        private static void ReverseIfTooFar(NPC npc, float maxDistance, BossRushModeBoss globalNPC)
        {
            if (globalNPC.hasLastPosition && npc.target >= 0 && npc.target < Main.maxPlayers && Main.player[npc.target].active)
            {
                Player target = Main.player[npc.target];
                float distanceSquared = Vector2.DistanceSquared(target.Center, npc.Center);
                float previousDistanceSquared = Vector2.DistanceSquared(target.Center, globalNPC.lastPosition + npc.Size / 2f);
                if (distanceSquared > maxDistance * maxDistance && distanceSquared >= previousDistanceSquared)
                {
                    Vector2 toTarget = Main.player[npc.target].position - npc.Center;

                    float targetRotation = toTarget.ToRotation();
                    float currentRotation = npc.velocity.ToRotation();

                    float rotation = MathHelper.WrapAngle(targetRotation - currentRotation);

                    npc.velocity = npc.velocity.RotatedBy(rotation);
                }
            }
        }
        /// <summary>
        /// Speeds up an npc by a certain amount. If the resulting speed is too high, it will try to get the velocity vector as close to maxMagnitude as possible
        /// </summary>
        /// <param name="npc">npc</param>
        /// <param name="mult">speed multiplier</param>
        /// <param name="maxMagnitude">Maximum magnitude of the velocity vector</param>
        private static void SpeedUpNPC(NPC npc, float mult, float maxMagnitude)
        {
            // try get as close to max speed as possible
            for (float tryMult = mult; tryMult > 1; tryMult -= 0.001f)
            {
                var newSpeed = npc.velocity * tryMult;
                if (!(newSpeed.Length() > maxMagnitude))
                {
                    npc.velocity = newSpeed;
                    break;
                }
            }

        }

        // ts pmo icl
        public override void OnKill(NPC npc)
        {
            if (!BossRushSystem.IsBossRushMode)
            {
                return;
            }
            if (BossRushSystem.CurrentBoss == npc.type)
            {
                if (BossRushSystem.CurrentBoss.OnKill != null) BossRushSystem.CurrentBoss.OnKill(npc, this);
            }
            bool isRelevantBoss = BossRushSystem.allBosses.Contains(npc.type)
                || npc.type == NPCID.Spazmatism
                || npc.type == NPCID.EaterofWorldsBody
                || npc.type == NPCID.EaterofWorldsTail
                || npc.type == NPCID.EaterofWorldsHead;
            if (isRelevantBoss && !BossRushSystem.HasCurrentBossAlive())
            {
                BossRushSystem.SummonNextBoss();
            }
            npc.netUpdate = true;
            BossRushSystem.bossRushNPCs.Remove(npc.whoAmI);
        }
        // public override bool PreKill(NPC npc)
        // {
        //     if (BossRushSystem.IsBossRushMode)
        //     {
                
        //     }
        //     return true;
        // }
       
    }
}
