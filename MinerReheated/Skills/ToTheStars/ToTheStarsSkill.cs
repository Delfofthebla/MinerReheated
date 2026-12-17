namespace MinerReheated.Skills.ToTheStars;

public class ToTheStarsSkill : StarJumpBase
{
    internal static readonly float ScorchingHeatCost = 20f;
    internal static readonly int Shots = 6;

    protected override int ShotCount => Shots;
    protected override float DamagePercent => MinerReheatedPlugin.Settings.ToTheStarsDamage.Value;
}
