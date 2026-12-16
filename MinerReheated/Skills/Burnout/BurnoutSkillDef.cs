using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using R2API;
using RoR2.Skills;
using UnityEngine;

namespace MinerReheated.Skills.Burnout;

internal static class BurnoutSkillDef
{
    public static readonly string NameToken = "MINERREHEATED_UTILITY_BURNOUT_NAME";
    public static readonly string DescriptionToken = "MINERREHEATED_UTILITY_BURNOUT_DESCRIPTION";

    private static readonly string SkillName = "MinerReheatedBurnout";

    public static SkillDef Create()
    {
        var skill = ScriptableObject.CreateInstance<ChainingSkillDef>();
        ((ScriptableObject)skill).name = SkillName;
        skill.skillName = SkillName;
        skill.skillNameToken = NameToken;
        skill.skillDescriptionToken = DescriptionToken;
        skill.icon = ReheatedBundle.BurnoutIcon;
        skill.activationStateMachineName = MinerModel.WeaponStateMachine;
        skill.activationState = new SerializableEntityStateType(typeof(BurnoutSkill));
        skill.interruptPriority = InterruptPriority.Skill;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.isCombatSkill = true;
        skill.canceledFromSprinting = false;
        skill.cancelSprintingOnActivation = false;

        ContentAddition.AddSkillDef(skill);
        return skill;
    }
}
