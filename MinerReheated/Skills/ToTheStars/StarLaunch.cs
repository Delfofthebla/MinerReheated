using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.ToTheStars;

internal static class StarLaunch
{
    private static readonly float LaunchSpeed = 22.5f;
    private static readonly float MaxLaunchSpeed = 30f;

    public static float UpwardSpeed(CharacterMotor motor) => motor
        ? Mathf.Max(0f, motor.velocity.y)
        : 0f;

    public static void Launch(CharacterMotor motor, float upwardSpeedBefore, float strengthPercent)
    {
        var cappedSpeed = Mathf.Min(LaunchSpeed + upwardSpeedBefore, MaxLaunchSpeed);
        var launchSpeed = Mathf.Max(upwardSpeedBefore, Percent.Of(cappedSpeed, strengthPercent));

        motor.Propel(new Vector3(motor.velocity.x, launchSpeed, motor.velocity.z));
    }
}
