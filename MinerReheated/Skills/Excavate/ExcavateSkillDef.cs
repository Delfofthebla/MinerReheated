using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Heat;
using R2API;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using MinerAssets = DiggerPlugin.Assets;

namespace MinerReheated.Skills.Excavate;

internal class ExcavateSkillDef : SteppedSkillDef, IScorchingDescription
{
    public static readonly string NameToken = "MINERREHEATED_PRIMARY_EXCAVATE_NAME";
    public static readonly string DescriptionToken = "MINERREHEATED_PRIMARY_EXCAVATE_DESCRIPTION";

    private static readonly string SkillName = "MinerReheatedExcavate";

    private SerializableEntityStateType _crushState = new(typeof(ExcavateCrush));

    public string ScorchingDescriptionToken { get; set; }

    public static ExcavateSkillDef Create()
    {
        var skill = CreateInstance<ExcavateSkillDef>();
        ((ScriptableObject)skill).name = SkillName;
        skill.skillName = SkillName;
        skill.skillNameToken = NameToken;
        skill.skillDescriptionToken = DescriptionToken;
        skill.icon = MinerAssets.icon1B;
        skill.activationStateMachineName = MinerModel.WeaponStateMachine;
        skill.activationState = new SerializableEntityStateType(typeof(ExcavateSwing));
        skill.stepCount = ExcavateSwing.SwingCount;
        skill.interruptPriority = InterruptPriority.Any;
        skill.baseRechargeInterval = 0f;
        skill.isCombatSkill = true;
        skill.canceledFromSprinting = false;
        skill.cancelSprintingOnActivation = true;

        ContentAddition.AddSkillDef(skill);
        return skill;
    }

    public override string GetCurrentDescriptionToken(GenericSkill skillSlot) => ScorchingDescriptionToken != null && skillSlot.IsScorching()
        ? ScorchingDescriptionToken
        : base.GetCurrentDescriptionToken(skillSlot);

    public override ref SerializableEntityStateType GetActivationState(GenericSkill skillSlot)
    {
        if (skillSlot.IsScorching())
            return ref _crushState;

        return ref activationState;
    }
}
