using EntityStates;
using MinerReheated.Heat;

namespace MinerReheated.Skills.Shared;

public abstract class ChainingSkillState : BaseSkillState
{
    public bool Finished { get; private set; }

    protected bool ChainedIntoNext { get; private set; }

    protected abstract InterruptPriority LockedInterruptPriority { get; }

    protected virtual bool ContinuesCastWhileHeld => false;

    private bool KeepsCasting => characterBody.IsScorching() && IsKeyDownAuthority() && activatorSkillSlot;

    private ChainingSkillDef ChainingSkill => activatorSkillSlot.skillDef as ChainingSkillDef;

    private bool WaitsForRecharge => ChainingSkill && ChainingSkill.ChainWaitsForRecharge(activatorSkillSlot);

    public override InterruptPriority GetMinimumInterruptPriority() => Finished
        ? InterruptPriority.Skill
        : LockedInterruptPriority;

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (isAuthority && Finished)
            ChainOrLeave();
    }

    public override void ModifyNextState(EntityState nextState)
    {
        base.ModifyNextState(nextState);
        ChainedIntoNext = nextState.GetType() == GetType();
    }

    protected void FinishOrChain()
    {
        Finished = true;
        ChainOrLeave();
    }

    private void ChainOrLeave()
    {
        if (outer.HasPendingState())
            return;

        if (!KeepsCasting)
        {
            outer.SetNextStateToMain();
            return;
        }

        if (ContinuesCastWhileHeld && ChainingSkill)
            outer.SetNextState(ChainingSkill.InstantiateNextState(activatorSkillSlot));
        else if (!activatorSkillSlot.ExecuteIfReady() && !WaitsForRecharge)
            outer.SetNextStateToMain();
    }
}
