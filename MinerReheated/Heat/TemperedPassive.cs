using RoR2;

namespace MinerReheated.Heat;

internal static class TemperedPassive
{
    public static readonly string NameToken = "MINERREHEATED_PASSIVE_TEMPERED_NAME";
    public static readonly string DescriptionToken = "MINERREHEATED_PASSIVE_TEMPERED_DESCRIPTION";
    public static readonly string ScorchingKeywordToken = "MINERREHEATED_KEYWORD_SCORCHING";

    public static SkillLocator.PassiveSkill Create() => new()
    {
        enabled = false,
        skillNameToken = NameToken,
        skillDescriptionToken = DescriptionToken,
        keywordToken = ScorchingKeywordToken,
    };
}
