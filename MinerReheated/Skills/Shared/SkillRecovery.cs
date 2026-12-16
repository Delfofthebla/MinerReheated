using EntityStates;
using RoR2;

namespace MinerReheated.Skills.Shared;

public abstract class SkillRecovery : ChainingSkillState
{
    private bool _invincible;

    protected abstract float Duration { get; }

    protected virtual float? InvincibilityLinger => null;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Pain;

    public static void Begin<TRecovery>(EntityStateMachine machine, GenericSkill activatorSkillSlot) where TRecovery : SkillRecovery, new()
    {
        var recovery = new TRecovery { activatorSkillSlot = activatorSkillSlot };

        if (recovery.Duration > 0f)
            machine.SetNextState(recovery);
        else
            machine.SetNextStateToMain();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _invincible = InvincibilityLinger.HasValue;

        if (_invincible)
            Invincibility.Grant(characterBody);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (fixedAge < Duration)
            return;

        EndInvincibility();

        if (isAuthority && !Finished)
            End();
    }

    public override void OnExit()
    {
        EndInvincibility();
        base.OnExit();
    }

    protected virtual void End() => FinishOrChain();

    private void EndInvincibility()
    {
        if (!_invincible)
            return;

        _invincible = false;
        Invincibility.Revoke(characterBody, InvincibilityLinger.Value);
    }
}
