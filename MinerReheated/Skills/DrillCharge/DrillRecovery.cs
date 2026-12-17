using EntityStates;
using MinerReheated.Skills.Shared;

namespace MinerReheated.Skills.DrillCharge;

public class DrillRecovery : SkillRecovery
{
    protected override float Duration => 0.3f;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Skill;
}
