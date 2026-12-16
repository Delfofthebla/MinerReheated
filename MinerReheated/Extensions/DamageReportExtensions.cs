using R2API;
using RoR2;

namespace MinerReheated;

internal static class DamageReportExtensions
{
    public static bool LandedWith(this DamageReport report, DamageAPI.ModdedDamageType type)
        => report.victimBody && report.damageInfo.procCoefficient > 0f && report.damageInfo.HasModdedDamageType(type);
}
