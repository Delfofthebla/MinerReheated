using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal static class BodySize
{
    private static readonly float FreeHeft = 3f;
    private static readonly float StoppingHeft = Mathf.Sqrt(2000f * 9.45f);
    private static readonly float FalloffPower = 2f;

    public static float SpeedShare(CharacterBody body)
    {
        if (!CarriedBody.CanCarry(body))
            return 0f;

        var heaviness = Mathf.InverseLerp(Mathf.Log(FreeHeft), Mathf.Log(StoppingHeft), Mathf.Log(Heft(body)));

        return 1f - Mathf.Pow(heaviness, FalloffPower);
    }

    public static float Weight(CharacterBody body) => 1f - SpeedShare(body);

    private static float Heft(CharacterBody body)
    {
        if (!body || !body.TryGetComponent<IPhysMotor>(out var motor) || !body.TryGetComponent<Collider>(out var collider))
            return FreeHeft;

        return Mathf.Sqrt(motor.mass * collider.bounds.size.y);
    }
}
