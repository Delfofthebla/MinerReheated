using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine.Networking;
using MinerPlugin = DiggerPlugin.DiggerPlugin;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.Burnout;

public class BurnoutExplosion : SkillRecovery
{
    internal static readonly float HealthCostPercent = 25f;

    private static readonly float ProcCoefficient = 1f;
    private static readonly float Radius = 14f;
    private static readonly float RecoveryDuration = 0.55f;

    protected override float Duration => RecoveryDuration / attackSpeedStat;

    public override void OnEnter()
    {
        base.OnEnter();
        Util.PlaySound(MinerSounds.Backblast, gameObject);
        BurnoutAnimations.PlayRelease(this, Duration);

        if (NetworkServer.active)
            PayHealth();

        if (isAuthority)
            Explode();
    }

    protected override void End() => outer.SetNextStateToMain();

    private void PayHealth() => healthComponent.TakeDamage(new DamageInfo
    {
        damage = Percent.Of(healthComponent.fullCombinedHealth, HealthCostPercent),
        position = characterBody.corePosition,
        damageType = DamageType.NonLethal | DamageType.BypassArmor,
        procCoefficient = 0f,
    });

    private void Explode()
    {
        var settings = MinerReheatedPlugin.Settings;
        var center = characterBody.corePosition;

        var blast = new BlastAttack
        {
            attacker = gameObject,
            teamIndex = GetTeam(),
            position = center,
            radius = Radius,
            baseDamage = Percent.Of(damageStat, settings.BurnoutDamage.Value),
            crit = RollCrit(),
            procCoefficient = ProcCoefficient,
            falloffModel = BlastAttack.FalloffModel.None,
            damageType = DamageTypeCombo.GenericUtility | DamageType.Stun1s,
            attackerFiltering = AttackerFiltering.NeverHitSelf,
        };

        blast.Fire();
        EffectManager.SpawnEffect(MinerPlugin.backblastEffect, new EffectData { origin = center, scale = Radius }, true);
        EffectManager.SpawnEffect(GameAssets.IgniteExplosion, new EffectData { origin = center, scale = Radius }, true);

        if (TryGetComponent<HeatController>(out var heat))
            heat.AddHeat(settings.BurnoutHeatGain.Value);
    }
}
