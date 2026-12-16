using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using MinerAssets = DiggerPlugin.Assets;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.Excavate;

public class ExcavateSwing : ExcavateStrike, SteppedSkillDef.IStepSetter
{
    private static readonly string[] Animations = [ExcavateAnimations.Swing1State, ExcavateAnimations.Swing2State];
    private static readonly string[] Muzzles = ["SwingRight", "SwingLeft"];

    private int _swingIndex;

    internal static int SwingCount => Animations.Length;

    protected override float DamagePercent => MinerReheatedPlugin.Settings.ExcavateDamage.Value;
    protected override float SoundTime => 0.19f;
    protected override float AttackStartTime => 0.245f;
    protected override float AttackEndTime => 0.525f;
    protected override float RecoilAmplitude => 0.5f;
    protected override string SwingSound => MinerSounds.Swing;
    protected override GameObject HitEffect => MinerAssets.hitFX;
    protected override string HitBoxGroupName => SkillHitBoxes.ExcavateSwing;

    public void SetStep(int step) => _swingIndex = step;

    public override void OnSerialize(NetworkWriter writer)
    {
        base.OnSerialize(writer);
        writer.Write(_swingIndex);
    }

    public override void OnDeserialize(NetworkReader reader)
    {
        base.OnDeserialize(reader);
        _swingIndex = reader.ReadInt32();
    }

    protected override void PlayStrikeAnimation()
    {
        PlayCrossfade(MinerModel.GestureLayer, MinerModel.EmptyState, CrossfadeDuration);
        PlayCrossfade(MinerModel.PickLayer, Animations[_swingIndex], CrossfadeDuration);
    }

    protected override void SpawnSwingEffects() => EffectManager.SimpleMuzzleFlash(MinerAssets.swingFX, gameObject, Muzzles[_swingIndex], false);
}
