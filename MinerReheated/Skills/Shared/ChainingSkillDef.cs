using System.Reflection;
using MinerReheated.Heat;
using RoR2;
using RoR2.Skills;
using Object = UnityEngine.Object;

namespace MinerReheated.Skills.Shared;

internal class ChainingSkillDef : SkillDef, IScorchingDescription
{
    private static readonly FieldInfo[] SkillDefFields = typeof(SkillDef).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    public string ScorchingDescriptionToken { get; set; }

    public static TSkillDef CopyOf<TSkillDef>(SkillDef source) where TSkillDef : ChainingSkillDef
    {
        var copy = CreateInstance<TSkillDef>();

        foreach (var field in SkillDefFields)
            field.SetValue(copy, field.GetValue(source));

        // SkillDef hides Object.name behind an obsolete property that returns null. Idk what I'm supposed to use instead but this works so...
        ((Object)copy).name = ((Object)source).name;

        return copy;
    }

    public override string GetCurrentDescriptionToken(GenericSkill skillSlot) => ScorchingDescriptionToken != null && skillSlot.IsScorching()
        ? ScorchingDescriptionToken
        : base.GetCurrentDescriptionToken(skillSlot);

    public sealed override bool CanExecute(GenericSkill skillSlot) => !InterruptsOwnCast(skillSlot) && base.CanExecute(skillSlot);

    public virtual bool ChainWaitsForRecharge(GenericSkill skillSlot) => false;

    private static bool InterruptsOwnCast(GenericSkill skillSlot)
        => skillSlot.stateMachine
            && skillSlot.stateMachine.state is ChainingSkillState { Finished: false } running
            && running.activatorSkillSlot == skillSlot;
}
