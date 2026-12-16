using EntityStates;
using MinerReheated.Settings;
using MinerReheated.Skills.Backblast;
using MinerReheated.Skills.Burnout;
using MinerReheated.Skills.DrillCharge;
using MinerReheated.Skills.ToTheStars;
using RoR2;

namespace MinerReheated.Survivor;

internal static class MinerTuning
{
    private static readonly float HealthGainPerLevel = 0.3f;
    private static readonly float RegenGainPerLevel = 0.2f;
    private static readonly float DamageGainPerLevel = 0.2f;

    public static void Apply()
    {
        var settings = MinerReheatedPlugin.Settings;

        ApplyCooldowns(settings);
        ApplyToBodies(settings);
    }

    private static void ApplyCooldowns(MinerSettings settings)
    {
        SetCooldown<DrillChargeSkill>(settings.DrillChargeCooldown.Value);
        SetCooldown<BackblastSkill>(settings.BackblastCooldown.Value);
        SetCooldown<BurnoutSkill>(settings.BurnoutCooldown.Value);
        SetCooldown<ToTheStarsSkill>(settings.ToTheStarsCooldown.Value);
        SetCooldown<StarboundScepterSkill>(settings.ToTheStarsCooldown.Value);
    }

    private static void SetCooldown<TState>(float seconds) where TState : EntityState
    {
        if (MinerSkills.TryGetSkill<TState>(out var skill))
            skill.baseRechargeInterval = seconds;
    }

    private static void ApplyToBodies(MinerSettings settings)
    {
        var prefab = ReheatedMiner.BodyPrefab;
        if (!prefab)
            return;

        var prefabBody = prefab.GetComponent<CharacterBody>();
        SetBaseStats(prefabBody, settings);

        if (prefabBody.bodyIndex == BodyIndex.None)
            return;

        foreach (var body in CharacterBody.readOnlyInstancesList)
        {
            if (body.bodyIndex != prefabBody.bodyIndex)
                continue;

            SetBaseStats(body, settings);
            RecalculateSkills(body);
            body.MarkAllStatsDirty();
        }
    }

    private static void SetBaseStats(CharacterBody body, MinerSettings settings)
    {
        body.baseMaxHealth = settings.BaseHealth.Value;
        body.levelMaxHealth = HealthGainPerLevel * settings.BaseHealth.Value;
        body.baseRegen = settings.BaseRegen.Value;
        body.levelRegen = RegenGainPerLevel * settings.BaseRegen.Value;
        body.baseArmor = settings.BaseArmor.Value;
        body.levelArmor = 0f;
        body.baseDamage = settings.BaseDamage.Value;
        body.levelDamage = DamageGainPerLevel * settings.BaseDamage.Value;
    }

    private static void RecalculateSkills(CharacterBody body)
    {
        if (!body.skillLocator)
            return;

        foreach (var skill in body.skillLocator.allSkills)
            skill.RecalculateValues();
    }
}
