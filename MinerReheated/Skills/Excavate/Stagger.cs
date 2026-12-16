using System;
using EntityStates;
using R2API;
using RoR2;

namespace MinerReheated.Skills.Excavate;

internal static class Stagger
{
    private static BuffDef _cooldownBuff;

    public static DamageAPI.ModdedDamageType Type { get; private set; }

    public static void Register()
    {
        Type = DamageAPI.ReserveDamageType();
        _cooldownBuff = CustomBuff.Register("MinerReheatedStaggerCooldown", canStack: false);
        GlobalEventManager.onServerDamageDealt += StaggerOnHit;
    }

    private static void StaggerOnHit(DamageReport report)
    {
        var settings = MinerReheatedPlugin.Settings;
        var duration = settings.ExcavateStaggerDuration.Value;
        if (duration <= 0f || !report.LandedWith(Type) || report.victimBody.HasBuff(_cooldownBuff))
            return;

        if (!Util.CheckRoll(settings.ExcavateStaggerChance.Value, report.attackerMaster))
            return;

        if (TryStagger(report.victimBody, duration))
            StartCooldown(report.victimBody, settings.ExcavateStaggerCooldown.Value);
    }

    private static void StartCooldown(CharacterBody victim, float cooldown)
    {
        if (cooldown > 0f)
            victim.AddTimedBuff(_cooldownBuff, cooldown);
    }

    private static bool TryStagger(CharacterBody victim, float duration)
    {
        if (!victim.TryGetComponent<SetStateOnHurt>(out var stateOnHurt) || StrongestDisable(stateOnHurt) is not { } priority)
            return false;

        var machine = stateOnHurt.targetStateMachine;
        if (!machine || IsDisable(machine.state) || IsDisable(machine.nextState) || !machine.CanInterruptState(priority))
            return false;

        var info = new SetStateOnHurt.CustomStateInfo
        {
            duration = ScaledDuration(stateOnHurt, priority, duration),
            genericUInt = (uint)priority,
        };

        stateOnHurt.SetCustomState(EntityStateCatalog.GetStateIndex(StaggerState(stateOnHurt)), priority, info);
        return true;
    }

    private static InterruptPriority? StrongestDisable(SetStateOnHurt stateOnHurt) => stateOnHurt switch
    {
        { canBeFrozen: true } => InterruptPriority.Frozen,
        { canBeStunned: true } => InterruptPriority.Stun,
        { canBeHitStunned: true } => InterruptPriority.Pain,
        _ => null,
    };

    private static bool IsDisable(EntityState state) => state is FrozenState or StunState or ShockState or ImmobilizeState or Staggered;

    private static Type StaggerState(SetStateOnHurt stateOnHurt) => stateOnHurt.canBeStunned
        ? typeof(StaggerStun)
        : typeof(Staggered);

    private static float ScaledDuration(SetStateOnHurt stateOnHurt, InterruptPriority priority, float duration)
    {
        if (stateOnHurt.canBeStunned)
            return stateOnHurt.GetModifiedDuration(duration, typeof(StunState));

        return priority == InterruptPriority.Frozen
            ? stateOnHurt.GetModifiedDuration(duration, typeof(FrozenState))
            : duration;
    }
}
