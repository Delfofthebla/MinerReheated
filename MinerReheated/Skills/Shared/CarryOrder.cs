using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal sealed record CarryOrder(HealthComponent Target, Vector3 Velocity, float Duration, float ExitSpeedShare = 1f)
{
    public static CarryOrder Toward(HealthComponent target, Vector3 destination, float duration)
    {
        var body = target.body;
        var gravity = body.FallsUnderGravity()
            ? Physics.gravity.y
            : 0f;

        return new CarryOrder(target, Trajectory.CalculateInitialVelocityFromTime(body.footPosition, destination, duration, gravity: gravity), duration);
    }

    public static CarryOrder Shove(HealthComponent target, Vector3 destination, float duration)
    {
        var foot = target.body.footPosition;
        var travel = ShovePath(target.body, destination - foot);

        return Toward(target, foot + BodySize.SpeedShare(target.body) * travel, duration);
    }

    public static Vector3 ShovePath(CharacterBody body, Vector3 offset) => body.FallsUnderGravity()
        ? Vector3.ProjectOnPlane(offset, Vector3.up)
        : offset;
}
