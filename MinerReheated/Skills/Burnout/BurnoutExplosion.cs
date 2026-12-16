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
    private static readonly float ProcCoefficient = 1f;

    protected override float Duration => MinerReheatedPlugin.Settings.BurnoutRecovery.Value / attackSpeedStat;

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

    private void PayHealth()
    {
        var cost = Percent.Of(healthComponent.fullCombinedHealth, MinerReheatedPlugin.Settings.BurnoutHealthCost.Value);
        if (cost <= 0f)
            return;

        healthComponent.TakeDamage(new DamageInfo
        {
            damage = cost,
            position = characterBody.corePosition,
            damageType = DamageType.NonLethal | DamageType.BypassArmor,
            procCoefficient = 0f,
        });
    }

    private void Explode()
    {
        var settings = MinerReheatedPlugin.Settings;
        var center = characterBody.corePosition;
        var radius = settings.BurnoutRadius.Value;

        var blast = new BlastAttack
        {
            attacker = gameObject,
            teamIndex = GetTeam(),
            position = center,
            radius = radius,
            baseDamage = Percent.Of(damageStat, settings.BurnoutDamage.Value),
            crit = RollCrit(),
            procCoefficient = ProcCoefficient,
            falloffModel = BlastAttack.FalloffModel.None,
            damageType = DamageTypeCombo.GenericUtility | DamageType.Stun1s,
            attackerFiltering = AttackerFiltering.NeverHitSelf,
        };

        blast.Fire();
        EffectManager.SpawnEffect(MinerPlugin.backblastEffect, new EffectData { origin = center, scale = radius }, true);
        EffectManager.SpawnEffect(GameAssets.IgniteExplosion, new EffectData { origin = center, scale = radius }, true);

        if (TryGetComponent<HeatController>(out var heat))
            heat.AddHeat(settings.BurnoutHeatGain.Value);
    }
}
