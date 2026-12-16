using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EntityStates;
using MinerReheated.Heat;
using MinerReheated.Settings;
using MinerReheated.Skills.Backblast;
using MinerReheated.Skills.Burnout;
using MinerReheated.Skills.DrillCharge;
using MinerReheated.Skills.Excavate;
using MinerReheated.Skills.ToTheStars;
using R2API;
using RoR2;

namespace MinerReheated.Survivor;

internal static class SkillDescriptions
{
    private static readonly string StunningKeyword = "KEYWORD_STUNNING";
    private static readonly string InterruptingKeyword = "MINERREHEATED_KEYWORD_INTERRUPTING";
    private static readonly string StaggeringKeyword = "MINERREHEATED_KEYWORD_STAGGERING";
    private static readonly string ExcavateScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_EXCAVATE";
    private static readonly string DrillChargeScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_DRILLCHARGE";
    private static readonly string BackblastScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_BACKBLAST";
    private static readonly string ToTheStarsScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_TOTHESTARS";

    private static readonly string NoStaggerVariant = "_NOSTAGGER";
    private static readonly string InterruptingVariant = "_INTERRUPTING";
    private static readonly string StunningVariant = "_STUNNING";
    private static readonly float StunningDuration = 1f;

    private static LanguageAPI.LanguageOverlay _numbers;

    public static void Apply()
    {
        var settings = MinerReheatedPlugin.Settings;

        Describe<ExcavateSwing>(ExcavateText(settings));
        Describe<DrillChargeSkill>(DrillChargeText(settings));
        Describe<BackblastSkill>(new SkillText(MinerSkills.BackblastDescriptionToken, [StunningKeyword, BackblastScorchingKeyword]));
        Describe<BurnoutSkill>(new SkillText(BurnoutSkillDef.DescriptionToken, [StunningKeyword]));
        Describe<ToTheStarsSkill>(new SkillText(MinerSkills.ToTheStarsDescriptionToken, [ToTheStarsScorchingKeyword]));
        Describe<StarboundScepterSkill>(new SkillText(MinerSkills.StarboundDescriptionToken, [StunningKeyword]));

        FillNumbers(settings);
    }

    private static Dictionary<string, float[]> Numbers(MinerSettings settings)
    {
        float[] excavate = [settings.ExcavateDamage.Value, settings.ExcavateStaggerChance.Value, ExcavateStrike.HeatPerHit];
        float[] drillCharge = [settings.DrillChargeTapDamage.Value, settings.DrillChargeDamage.Value];

        return new Dictionary<string, float[]>
        {
            [TemperedPassive.ScorchingKeywordToken] = [settings.ScorchingDuration.Value],
            [ExcavateSkillDef.DescriptionToken] = excavate,
            [ExcavateSkillDef.DescriptionToken + NoStaggerVariant] = excavate,
            [ExcavateScorchingKeyword] = [settings.ExcavateScorchingDamage.Value, settings.ExcavateScorchingFollowUpDamage.Value],
            [StaggeringKeyword] = [settings.ExcavateStaggerCooldown.Value],
            [MinerSkills.DrillChargeDescriptionToken] = drillCharge,
            [MinerSkills.DrillChargeDescriptionToken + InterruptingVariant] = drillCharge,
            [MinerSkills.DrillChargeDescriptionToken + StunningVariant] = drillCharge,
            [DrillChargeScorchingKeyword] = [DrillChargeSkill.ScorchingHeatCost],
            [MinerSkills.BackblastDescriptionToken] = [settings.BackblastDamage.Value],
            [BackblastScorchingKeyword] = [settings.BackblastScorchingDamage.Value],
            [BurnoutSkillDef.DescriptionToken] = [settings.BurnoutHealthCost.Value, settings.BurnoutDamage.Value, settings.BurnoutHeatGain.Value],
            [MinerSkills.ToTheStarsDescriptionToken] = [settings.ToTheStarsShotCount.Value, settings.ToTheStarsDamage.Value],
            [ToTheStarsScorchingKeyword] = [ToTheStarsSkill.ScorchingHeatCost],
            [MinerSkills.StarboundDescriptionToken] =
            [
                settings.StarboundShotCount.Value,
                settings.StarboundDamage.Value,
                StarboundScepterSkill.ScorchingHeatCost,
            ],
        };
    }

    private static void FillNumbers(MinerSettings settings)
    {
        // The overlay hides the templates it was filled from, so it comes off before they're read again.
        _numbers?.Remove();

        var text = Numbers(settings).ToDictionary(entry => entry.Key, entry => Fill(Language.GetString(entry.Key), entry.Value));
        _numbers = LanguageAPI.AddOverlay(text, Language.currentLanguageName);
    }

    private static string Fill(string template, float[] numbers)
    {
        try
        {
            return string.Format(template, [.. numbers.Select(number => number.ToString("0.##", CultureInfo.InvariantCulture))]);
        }
        catch (FormatException)
        {
            return template;
        }
    }

    private static SkillText ExcavateText(MinerSettings settings) => settings.ExcavateStaggerDuration.Value > 0f && settings.ExcavateStaggerChance.Value > 0f
        ? new SkillText(ExcavateSkillDef.DescriptionToken, [StaggeringKeyword, ExcavateScorchingKeyword])
        : new SkillText(ExcavateSkillDef.DescriptionToken + NoStaggerVariant, [ExcavateScorchingKeyword]);

    private static SkillText DrillChargeText(MinerSettings settings)
    {
        var token = MinerSkills.DrillChargeDescriptionToken;
        var stunDuration = settings.DrillChargeStunDuration.Value;
        if (stunDuration <= 0f || settings.DrillChargeProcCoefficient.Value <= 0f)
            return new SkillText(token, [DrillChargeScorchingKeyword]);

        return stunDuration >= StunningDuration
            ? new SkillText(token + StunningVariant, [StunningKeyword, DrillChargeScorchingKeyword])
            : new SkillText(token + InterruptingVariant, [InterruptingKeyword, DrillChargeScorchingKeyword]);
    }

    private static void Describe<TState>(SkillText text) where TState : EntityState
    {
        if (!MinerSkills.TryGetSkill<TState>(out var skill))
            return;

        skill.skillDescriptionToken = text.DescriptionToken;
        skill.keywordTokens = text.Keywords;
    }

    private sealed record SkillText(string DescriptionToken, string[] Keywords);
}
