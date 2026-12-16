using RoR2;

namespace MinerReheated.Skills.ToTheStars;

public class StarboundScepterSkill : StarJumpBase
{
    internal static readonly float ScorchingHeatCost = 15f;

    protected override int ShotCount => MinerReheatedPlugin.Settings.StarboundShotCount.Value;
    protected override float DamagePercent => MinerReheatedPlugin.Settings.StarboundDamage.Value;
    protected override DamageTypeCombo ShotDamageType => DamageTypeCombo.GenericSpecial | DamageType.Stun1s;
}
