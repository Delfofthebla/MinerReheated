using EntityStates;
using MinerReheated.Skills.Shared;

namespace MinerReheated.Skills.Backblast;

public class BackblastRecovery : SkillRecovery
{
    protected override float Duration => MinerReheatedPlugin.Settings.BackblastRecovery.Value;

    protected override float? InvincibilityLinger => BackblastSkill.InvincibilityLinger;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Skill;

    protected override void End() => outer.SetNextStateToMain();
}
