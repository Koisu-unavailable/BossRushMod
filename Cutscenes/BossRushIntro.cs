using System;
using System.Collections.Generic;
using System.Reflection;
using BossRush.Systems;
using Luminance.Core.Cutscenes;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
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
    private const float FlashFadeSeconds = 0.35f;
    private const float OtherSoundsFadeSeconds = 2f;
    private const float RingSoundVolume = 1f;
    private const float MinimumDisplacement = 1f;
    private const float MaximumDisplacement = 5f;

    // SoundPlayer has no public enumeration API for active sounds.
    private static readonly FieldInfo TrackedSoundsField = typeof(SoundPlayer)
        .GetField("_trackedSounds", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly SoundStyle RingSound = new("BossRush/Assets/Sound/ring")
    {
        IsLooped = true
    };

    public override int CutsceneLength => !BossRushConfig.Instance.ShortIntroCutscene ? 60 * 60 : 60 * 10;

    private int nextGlitchStart;
    private int glitchEnd;
    private int ringSoundRampTimer;
    private SlotId? ringSoundSlot;
    private readonly Dictionary<ActiveSound, float> originalSoundVolumes = new();
    private float originalMusicVolume;
    private float lastRemainingVolume = 1f;
    private bool audioVolumesCaptured;

    public override void OnBegin()
    {
        Main.NewText(Language.GetText("Mods.BossRush.Misc.Dizzy").ToString(), new Color(175, 75, 255));

        if (!Main.dedServ)
        {
            originalMusicVolume = Main.musicVolume;
            lastRemainingVolume = 1f;
            originalSoundVolumes.Clear();
            audioVolumesCaptured = true;
        }

        nextGlitchStart = 0;
        ringSoundRampTimer = 0;
        glitchEnd = Main.rand.Next(
            TicksPerSecond * MinimumFlashDurationSeconds,
            TicksPerSecond * MaximumFlashDurationSeconds + 1);
    }

    public override void Update()
    {
        if (Main.dedServ)
            return;

        ringSoundRampTimer = Math.Min(ringSoundRampTimer + 1, CutsceneLength);
        float soundProgress = (float)ringSoundRampTimer / CutsceneLength;
        soundProgress *= soundProgress;
        UpdateRingSound(soundProgress);
        float otherSoundFadeProgress = MathHelper.Clamp(
            ringSoundRampTimer / (TicksPerSecond * OtherSoundsFadeSeconds), 0f, 1f);
        FadeOtherSounds(otherSoundFadeProgress);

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
        int finalFlashStart = CutsceneLength - TicksPerSecond * MaximumFlashDurationSeconds;
        bool finalFlash = Timer >= finalFlashStart;
        int activeFlashStart = finalFlash ? finalFlashStart : nextGlitchStart;
        int activeFlashEnd = finalFlash ? CutsceneLength : glitchEnd;
        float fadeFrames = TicksPerSecond * FlashFadeSeconds;
        float opacity = MathHelper.Clamp(Math.Min(
            (Timer - activeFlashStart) / fadeFrames,
            (activeFlashEnd - Timer) / fadeFrames), 0f, 1f);

        Filters.Scene["BossRush:Glitch"].GetShader()
            .UseGlobalOpacity(opacity)
            .UseTargetPosition(new Vector2(displacement, GlitchBandHeight));

    }

    private void UpdateRingSound(float cutsceneProgress)
    {
        if (ringSoundSlot.HasValue && SoundEngine.TryGetActiveSound(ringSoundSlot.Value, out ActiveSound activeSound))
        {
            activeSound.Volume = RingSoundVolume * cutsceneProgress;
            return;
        }

        ringSoundSlot = SoundEngine.PlaySound(RingSound);
        if (SoundEngine.TryGetActiveSound(ringSoundSlot.Value, out activeSound))
            activeSound.Volume = RingSoundVolume * cutsceneProgress;
    }

    private void StopRingSound()
    {
        if (ringSoundSlot.HasValue && SoundEngine.TryGetActiveSound(ringSoundSlot.Value, out ActiveSound activeSound))
            activeSound.Stop();

        ringSoundSlot = null;
    }

    private void FadeOtherSounds(float cutsceneProgress)
    {
        float remainingVolume = 1f - cutsceneProgress;
        if (lastRemainingVolume > 0f)
            originalMusicVolume = Main.musicVolume / lastRemainingVolume;
        Main.musicVolume = originalMusicVolume * remainingVolume;

        if (TrackedSoundsField?.GetValue(SoundEngine.SoundPlayer) is not IEnumerable<ActiveSound> activeSounds)
        {
            lastRemainingVolume = remainingVolume;
            return;
        }

        ActiveSound introSound = null;
        if (ringSoundSlot.HasValue)
            SoundEngine.TryGetActiveSound(ringSoundSlot.Value, out introSound);

        foreach (ActiveSound activeSound in activeSounds)
        {
            if (!activeSound.IsPlaying || ReferenceEquals(activeSound, introSound))
                continue;

            if (!originalSoundVolumes.TryGetValue(activeSound, out float originalVolume))
            {
                originalVolume = activeSound.Volume;
            }
            else if (lastRemainingVolume > 0f)
            {
                originalVolume = activeSound.Volume / lastRemainingVolume;
            }

            originalSoundVolumes[activeSound] = originalVolume;
            activeSound.Volume = originalVolume * remainingVolume;
        }

        lastRemainingVolume = remainingVolume;
    }

    private void RestoreAudioVolumes()
    {
        if (!audioVolumesCaptured)
            return;

        foreach (KeyValuePair<ActiveSound, float> soundVolume in originalSoundVolumes)
            soundVolume.Key.Volume = soundVolume.Value;

        Main.musicVolume = originalMusicVolume;
        originalSoundVolumes.Clear();
        lastRemainingVolume = 1f;
        audioVolumesCaptured = false;
    }

    public override void OnEnd()
    {
        BossRush.logger.Debug("Ending boss rush intro cutscene");
        if (!Main.dedServ)
        {
            Filters.Scene["BossRush:Glitch"].Deactivate();
            StopRingSound();
            RestoreAudioVolumes();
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
