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
    private static readonly string StaggeringKeyword = "MINERREHEATED_KEYWORD_STAGGERING";
    private static readonly string ExcavateScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_EXCAVATE";
    private static readonly string DrillChargeScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_DRILLCHARGE";
    private static readonly string BackblastScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_BACKBLAST";
    private static readonly string ToTheStarsScorchingKeyword = "MINERREHEATED_KEYWORD_SCORCHING_TOTHESTARS";

    private static readonly string NoStaggerVariant = "_NOSTAGGER";
    private static readonly string ScorchingVariant = "_SCORCHING";

    private static LanguageAPI.LanguageOverlay _numbers;

    public static void Apply()
    {
        var settings = MinerReheatedPlugin.Settings;

        Describe<ExcavateSwing>(ExcavateText(settings));
        Describe<DrillChargeSkill>(WithScorchingForm(MinerSkills.DrillChargeDescriptionToken, [DrillChargeScorchingKeyword]));
        Describe<BackblastSkill>(WithScorchingForm(MinerSkills.BackblastDescriptionToken, [StunningKeyword, BackblastScorchingKeyword]));
        Describe<BurnoutSkill>(new SkillText(BurnoutSkillDef.DescriptionToken, [StunningKeyword]));
        Describe<ToTheStarsSkill>(WithScorchingForm(MinerSkills.ToTheStarsDescriptionToken, [ToTheStarsScorchingKeyword]));
        Describe<StarboundScepterSkill>(WithScorchingForm(MinerSkills.StarboundDescriptionToken, [StunningKeyword]));

        FillNumbers(settings);
    }

    private static Dictionary<string, float[]> Numbers(MinerSettings settings)
    {
        float[] excavate = [settings.ExcavateDamage.Value, settings.ExcavateStaggerChance.Value, ExcavateStrike.HeatPerHit];
        float[] excavateScorching =
        [
            settings.ExcavateScorchingDamage.Value,
            settings.ExcavateStaggerChance.Value,
            settings.ExcavateScorchingFollowUpDamage.Value,
            ExcavateStrike.HeatPerHit,
        ];
        float[] drillCharge = [settings.DrillChargeTapDamage.Value, settings.DrillChargeDamage.Value, DrillChargeSkill.ScorchingHeatCost];
        float[] toTheStars = [ToTheStarsSkill.Shots, settings.ToTheStarsDamage.Value, ToTheStarsSkill.ScorchingHeatCost];
        float[] starbound = [StarboundScepterSkill.Shots, settings.StarboundDamage.Value, StarboundScepterSkill.ScorchingHeatCost];

        return new Dictionary<string, float[]>
        {
            [ExcavateSkillDef.DescriptionToken] = excavate,
            [ExcavateSkillDef.DescriptionToken + NoStaggerVariant] = excavate,
            [ExcavateSkillDef.DescriptionToken + ScorchingVariant] = excavateScorching,
            [ExcavateSkillDef.DescriptionToken + NoStaggerVariant + ScorchingVariant] = excavateScorching,
            [ExcavateScorchingKeyword] = [settings.ExcavateScorchingDamage.Value, settings.ExcavateScorchingFollowUpDamage.Value],
            [StaggeringKeyword] = [Stagger.Cooldown],
            [MinerSkills.DrillChargeDescriptionToken] = drillCharge,
            [MinerSkills.DrillChargeDescriptionToken + ScorchingVariant] = drillCharge,
            [DrillChargeScorchingKeyword] = [DrillChargeSkill.ScorchingHeatCost],
            [MinerSkills.BackblastDescriptionToken] = [settings.BackblastDamage.Value],
            [MinerSkills.BackblastDescriptionToken + ScorchingVariant] = [settings.BackblastScorchingDamage.Value],
            [BackblastScorchingKeyword] = [settings.BackblastScorchingDamage.Value],
            [BurnoutSkillDef.DescriptionToken] = [BurnoutExplosion.HealthCostPercent, settings.BurnoutDamage.Value, settings.BurnoutHeatGain.Value],
            [MinerSkills.ToTheStarsDescriptionToken] = toTheStars,
            [MinerSkills.ToTheStarsDescriptionToken + ScorchingVariant] = toTheStars,
            [ToTheStarsScorchingKeyword] = [ToTheStarsSkill.ScorchingHeatCost],
            [MinerSkills.StarboundDescriptionToken] = starbound,
            [MinerSkills.StarboundDescriptionToken + ScorchingVariant] = starbound,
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
        ? WithScorchingForm(ExcavateSkillDef.DescriptionToken, [StaggeringKeyword, ExcavateScorchingKeyword])
        : WithScorchingForm(ExcavateSkillDef.DescriptionToken + NoStaggerVariant, [ExcavateScorchingKeyword]);

    private static SkillText WithScorchingForm(string descriptionToken, string[] keywords) => new(descriptionToken, keywords, descriptionToken + ScorchingVariant);

    private static void Describe<TState>(SkillText text) where TState : EntityState
    {
        if (!MinerSkills.TryGetSkill<TState>(out var skill))
            return;

        skill.skillDescriptionToken = text.DescriptionToken;
        skill.keywordTokens = text.Keywords;

        if (skill is IScorchingDescription scorching)
            scorching.ScorchingDescriptionToken = text.ScorchingDescriptionToken;
    }

    private sealed record SkillText(string DescriptionToken, string[] Keywords, string ScorchingDescriptionToken = null);
}
