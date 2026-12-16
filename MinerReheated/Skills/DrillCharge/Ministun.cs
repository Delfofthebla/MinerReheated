using R2API;
using RoR2;

namespace MinerReheated.Skills.DrillCharge;

internal static class Ministun
{
    public static DamageAPI.ModdedDamageType Type { get; private set; }

    public static void Register()
    {
        Type = DamageAPI.ReserveDamageType();
        GlobalEventManager.onServerDamageDealt += MiniStunOnHit;
    }

    private static void MiniStunOnHit(DamageReport report)
    {
        var duration = MinerReheatedPlugin.Settings.DrillChargeStunDuration.Value;
        if (duration <= 0f || !report.LandedWith(Type))
            return;

        SetStateOnHurt.SetStunOnObject(report.victimBody.gameObject, duration);
    }
}
