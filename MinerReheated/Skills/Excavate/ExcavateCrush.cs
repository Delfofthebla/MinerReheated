using EntityStates.Loader;
using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.Excavate;

public class ExcavateCrush : ExcavateStrike
{
    private static readonly float ExplosionScale = 3f;
    private static readonly float TrailScale = 0.1f;
    private static readonly float LeftTrailOffset = -0.5f;
    private static readonly float RightTrailOffset = 1f;
    private static readonly float FollowUpTime = 0.48f;
    private static readonly float FollowUpProcCoefficient = 0.5f;

    private bool _followedUp;

    protected override float DamagePercent => MinerReheatedPlugin.Settings.ExcavateScorchingDamage.Value;
    protected override float SoundTime => 0.195f;
    protected override float AttackStartTime => 0.245f;
    protected override float AttackEndTime => 0.395f;
    protected override float RecoilAmplitude => 1f;
    protected override string SwingSound => MinerSounds.Crush;
    protected override GameObject HitEffect => LoaderMeleeAttack.overchargeImpactEffectPrefab;
    protected override string HitBoxGroupName => SkillHitBoxes.ExcavateCrush;

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (isAuthority && !_followedUp && fixedAge >= FollowUpTime / attackSpeedStat)
            FollowUp();
    }

    protected override void PlayStrikeAnimation()
    {
        PlayCrossfade(MinerModel.PickLayer, MinerModel.EmptyState, CrossfadeDuration);
        PlayCrossfade(MinerModel.GestureLayer, ExcavateAnimations.CrushState, CrossfadeDuration);
    }

    protected override void SpawnSwingEffects()
    {
        var aimRay = GetAimRay();
        var side = Vector3.Cross(aimRay.direction, Vector3.up).normalized;
        var explosionOrigin = FindModelChild(MinerModel.CrushExplosionMuzzle).position;

        EffectManager.SpawnEffect(GameAssets.OmniExplosion, new EffectData { origin = explosionOrigin, scale = ExplosionScale }, false);
        EffectManager.SpawnEffect(GameAssets.LemurianBiteTrail, new EffectData { origin = aimRay.origin + LeftTrailOffset * side, scale = TrailScale }, false);
        EffectManager.SpawnEffect(GameAssets.LemurianBiteTrail, new EffectData { origin = aimRay.origin + RightTrailOffset * side, scale = TrailScale }, false);
    }

    private void FollowUp()
    {
        _followedUp = true;
        CreateAttack(MinerReheatedPlugin.Settings.ExcavateScorchingFollowUpDamage.Value, FollowUpProcCoefficient).Fire();
    }
}
