using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal static class BodySize
{
    private static readonly float FreeHeft = 3f;
    private static readonly float StoppingHeft = Mathf.Sqrt(2000f * 9.45f);
    private static readonly float FalloffPower = 2f;
    private static readonly float LeastMovingShare = 0.01f;

    public static float SpeedShare(CharacterBody body)
    {
        if (!CanBeMoved(body))
            return 0f;

        var heaviness = Mathf.InverseLerp(Mathf.Log(FreeHeft), Mathf.Log(StoppingHeft), Mathf.Log(Heft(body)));

        return 1f - Mathf.Pow(heaviness, FalloffPower);
    }

    public static bool IsMovable(CharacterBody body) => SpeedShare(body) >= LeastMovingShare;

    public static bool CanBeMoved(CharacterBody body)
        => body.TryGetComponent<IPhysMotor>(out _)
            && !body.TryGetComponent<WormBodyPositions2>(out _)
            && !body.bodyFlags.HasFlag(CharacterBody.BodyFlags.Unmovable)
            && !body.healthComponent.IsImmuneToPhysicsForces();

    private static float Heft(CharacterBody body)
    {
        if (!body.TryGetComponent<IPhysMotor>(out var motor) || !body.TryGetComponent<Collider>(out var collider))
            return FreeHeft;

        return Mathf.Sqrt(motor.mass * collider.bounds.size.y);
    }
}
