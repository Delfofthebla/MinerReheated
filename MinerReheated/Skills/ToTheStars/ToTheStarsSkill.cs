namespace MinerReheated.Skills.ToTheStars;

public class ToTheStarsSkill : StarJumpBase
{
    internal static readonly float ScorchingHeatCost = 20f;

    protected override int ShotCount => MinerReheatedPlugin.Settings.ToTheStarsShotCount.Value;
    protected override float DamagePercent => MinerReheatedPlugin.Settings.ToTheStarsDamage.Value;
}
