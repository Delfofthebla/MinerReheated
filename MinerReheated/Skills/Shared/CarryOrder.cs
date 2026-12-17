using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal sealed record CarryOrder(HealthComponent Target, Vector3 Velocity, float Duration, float ExitSpeedShare = 1f)
{
    public static CarryOrder Toward(HealthComponent target, Vector3 destination, float duration) => new(target, target.body.VelocityToReach(destination, duration), duration);
}
