using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using EntityStates;
using EntityStates.Digger;
using MinerReheated.Heat;
using MinerReheated.Heat.Visuals;
using MinerReheated.Skills.Backblast;
using MinerReheated.Skills.Burnout;
using MinerReheated.Skills.DrillCharge;
using MinerReheated.Skills.Excavate;
using MinerReheated.Skills.Shared;
using MinerReheated.Skills.ToTheStars;
using R2API;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using MinerFiles = DiggerUnearthed.Module.Files;
using MinerPlugin = DiggerPlugin.DiggerPlugin;
using Object = UnityEngine.Object;

namespace MinerReheated.Survivor;

internal static class MinerSkills
{
    public static readonly string DrillChargeDescriptionToken = "MINERREHEATED_SECONDARY_DRILLCHARGE_DESCRIPTION";
    public static readonly string BackblastDescriptionToken = "MINERREHEATED_UTILITY_BACKBLAST_DESCRIPTION";
    public static readonly string ToTheStarsDescriptionToken = "MINERREHEATED_SPECIAL_TOTHESTARS_DESCRIPTION";
    public static readonly string StarboundDescriptionToken = "MINERREHEATED_SPECIAL_STARBOUND_DESCRIPTION";

    private static readonly Dictionary<Type, ReheatedSkill> ReheatedSkills = new()
    {
        [typeof(DrillChargeStart)] = new ReheatedSkill(typeof(DrillChargeSkill), "MinerReheatedDrillCharge", DrillChargeDescriptionToken, DrillChargeSkill.ScorchingHeatCost),
        [typeof(BackBlast)] = new ReheatedSkill(typeof(BackblastSkill), "MinerReheatedBackblast", BackblastDescriptionToken, null),
        [typeof(ToTheStarsClassic)] = new ReheatedSkill(typeof(ToTheStarsSkill), "MinerReheatedToTheStars", ToTheStarsDescriptionToken, ToTheStarsSkill.ScorchingHeatCost),
        [typeof(ToTheStarsClassicScepter)] = new ReheatedSkill(typeof(StarboundScepterSkill), "MinerReheatedStarbound", StarboundDescriptionToken, StarboundScepterSkill.ScorchingHeatCost),
    };

    private static readonly string MinerBundleFolder = "AssetBundles";
    private static readonly string MinerBundleName = "digger";
    private static readonly HashSet<Type> HeldRepeatStates = [typeof(ExcavateSwing)];
    private static readonly Dictionary<Type, SkillDef> _skillsByState = new();

    public static void Install()
    {
        foreach (var skill in ReheatedSkills.Values)
            ContentAddition.AddEntityState(skill.State, out _);

        ContentAddition.AddEntityState<ExcavateSwing>(out _);
        ContentAddition.AddEntityState<ExcavateCrush>(out _);
        ContentAddition.AddEntityState<Staggered>(out _);
        ContentAddition.AddEntityState<StaggerStun>(out _);
        ContentAddition.AddEntityState<DrillRecovery>(out _);
        ContentAddition.AddEntityState<BackblastRecovery>(out _);
        ContentAddition.AddEntityState<BurnoutSkill>(out _);
        ContentAddition.AddEntityState<BurnoutExplosion>(out _);
    }

    public static bool TryGetSkill<TState>(out SkillDef skill) where TState : EntityState => _skillsByState.TryGetValue(typeof(TState), out skill);

    public static void AddTo(GameObject body)
    {
        var minerSkills = MinerPlugin.characterBodyPrefab.GetComponent<SkillLocator>();
        var skillLocator = body.GetComponent<SkillLocator>();

        DestroySkillSlots(body);

        skillLocator.passiveSkill = TemperedPassive.Create();
        skillLocator.primary = AddSlot(body, "Primary", [Variant(Register(ExcavateSkillDef.Create()))]);
        skillLocator.secondary = AddSlot(body, "Secondary", ReheatedVariants(minerSkills.secondary));
        skillLocator.utility = AddSlot(body, "Utility", [.. ReheatedVariants(minerSkills.utility), Variant(Register(BurnoutSkillDef.Create()))]);
        skillLocator.special = AddSlot(body, "Special", ReheatedVariants(minerSkills.special));

        if (MinerPlugin.scepterSpecialClassicSkillDef)
            AddStarbound(body, Reheated(MinerPlugin.scepterSpecialClassicSkillDef));

        body.AddComponent<HeatController>();
        body.AddComponent<ScorchingLook>();
        body.AddComponent<DrillMotion>();
        SkillHitBoxes.AddTo(body);
        AddAnimatorStates(body);
    }

    private static void AddAnimatorStates(GameObject body)
    {
        var animator = body.GetComponent<ModelLocator>().modelTransform.GetComponent<Animator>();
        var controller = animator.runtimeAnimatorController;
        var modifications = new AnimatorModifications(MetadataHelper.GetMetadata(typeof(MinerReheatedPlugin)));

        ExcavateAnimations.AddTo(modifications);
        BurnoutAnimations.AddTo(modifications);

        AnimationsAPI.AddModifications(MinerFiles.GetPathToFile(MinerBundleFolder, MinerBundleName), controller, modifications);
        AnimationsAPI.AddAnimatorController(animator, controller);
    }

    private static void DestroySkillSlots(GameObject body)
    {
        foreach (var slot in body.GetComponentsInChildren<GenericSkill>())
            Object.DestroyImmediate(slot);
    }

    private static GenericSkill AddSlot(GameObject body, string slotName, SkillFamily.Variant[] variants)
    {
        var family = ScriptableObject.CreateInstance<SkillFamily>();
        ((ScriptableObject)family).name = $"{body.name}{slotName}Family";
        family.variants = variants;
        ContentAddition.AddSkillFamily(family);

        var slot = body.AddComponent<GenericSkill>();
        slot.skillName = slotName;
        slot._skillFamily = family;

        return slot;
    }

    private static SkillFamily.Variant[] ReheatedVariants(GenericSkill minerSlot) => minerSlot.skillFamily.variants
        .Where(variant => ReheatedSkills.ContainsKey(variant.skillDef.activationState.stateType))
        .Select(variant => Variant(Reheated(variant.skillDef), variant.unlockableDef))
        .ToArray();

    private static SkillFamily.Variant Variant(SkillDef skill, UnlockableDef unlockable = null) => new()
    {
        skillDef = skill,
        unlockableDef = unlockable,
        viewableNode = new ViewablesCatalog.Node(skill.skillNameToken, false),
    };

    private static SkillDef Reheated(SkillDef minerSkill)
    {
        var reheated = ReheatedSkills[minerSkill.activationState.stateType];

        var skill = reheated.HeatCost is null
            ? ChainingSkillDef.CopyOf<ChainingSkillDef>(minerSkill)
            : HeatSkillDef.CopyOf(minerSkill, reheated.HeatCost.Value);

        ((ScriptableObject)skill).name = reheated.Name;
        skill.skillName = reheated.Name;
        skill.skillDescriptionToken = reheated.DescriptionToken;
        skill.activationState = new SerializableEntityStateType(reheated.State);
        ContentAddition.AddSkillDef(skill);

        return Register(skill);
    }

    private static SkillDef Register(SkillDef skill)
    {
        var state = skill.activationState.stateType;
        _skillsByState[state] = skill;
        skill.mustKeyPress = !HeldRepeatStates.Contains(state);

        return skill;
    }

    private static void AddStarbound(GameObject body, SkillDef starbound)
    {
        if (MinerPlugin.ancientScepterInstalled && TryGetSkill<ToTheStarsSkill>(out var toTheStars))
            AncientScepterCompat.AddScepterSkill(starbound, body.name, toTheStars);
    }

    private sealed record ReheatedSkill(Type State, string Name, string DescriptionToken, float? HeatCost);
}
