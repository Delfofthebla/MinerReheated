using EntityStates;
using MinerReheated.Skills.Shared;
using RoR2;
using RoR2.Skills;

namespace MinerReheated.Heat;

internal class HeatSkillDef : ChainingSkillDef
{
    private static readonly float ScorchingRechargeInterval = 0.5f;

    public float HeatCost { get; private set; }

    public static HeatSkillDef CopyOf(SkillDef source, float heatCost)
    {
        var copy = CopyOf<HeatSkillDef>(source);
        copy.HeatCost = heatCost;

        return copy;
    }

    public override BaseSkillInstanceData OnAssigned(GenericSkill skillSlot) => new InstanceData();

    public override float GetRechargeInterval(GenericSkill skillSlot) => IsOnScorchingRecharge(skillSlot)
        ? ScorchingRechargeInterval
        : base.GetRechargeInterval(skillSlot);

    public override bool ChainWaitsForRecharge(GenericSkill skillSlot) => !skillSlot.IsReady() && IsOnScorchingRecharge(skillSlot);

    public override void OnExecute(GenericSkill skillSlot)
    {
        if (skillSlot.IsScorching() && skillSlot.skillInstanceData is InstanceData data)
        {
            data.ScorchingRecharge = true;
            skillSlot.RecalculateValues();
        }

        base.OnExecute(skillSlot);
    }

    public override void OnFixedUpdate(GenericSkill skillSlot, float deltaTime)
    {
        base.OnFixedUpdate(skillSlot, deltaTime);

        if (skillSlot.skillInstanceData is not InstanceData data)
            return;

        if (data.ScorchingRecharge && skillSlot.stock > data.LastStock)
        {
            data.ScorchingRecharge = false;
            skillSlot.RecalculateValues();
        }

        data.LastStock = skillSlot.stock;
    }

    public override EntityState InstantiateNextState(GenericSkill skillSlot)
    {
        var state = base.InstantiateNextState(skillSlot);
        if (HeatCost > 0f && skillSlot.IsScorching())
            ChargeHeat(skillSlot, state);

        return state;
    }

    private static bool IsOnScorchingRecharge(GenericSkill skillSlot) => skillSlot.skillInstanceData is InstanceData { ScorchingRecharge: true };

    private void ChargeHeat(GenericSkill skillSlot, EntityState state)
    {
        if (state is IDeferredHeatCost deferred)
        {
            deferred.OweHeat(HeatCost);
            return;
        }

        if (skillSlot.TryGetComponent<HeatController>(out var heat))
            heat.Spend(HeatCost);
    }

    private sealed class InstanceData : BaseSkillInstanceData
    {
        public bool ScorchingRecharge { get; set; }
        public int LastStock { get; set; }
    }
}
