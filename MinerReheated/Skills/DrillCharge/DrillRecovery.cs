using EntityStates;
using MinerReheated.Skills.Shared;

namespace MinerReheated.Skills.DrillCharge;

public class DrillRecovery : SkillRecovery
{
    protected override float Duration => MinerReheatedPlugin.Settings.DrillChargeRecovery.Value;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Skill;
}
