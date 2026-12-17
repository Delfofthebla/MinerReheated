using RoR2;
using UnityEngine;

namespace MinerReheated;

internal static class MotorExtensions
{
    public static void Propel(this CharacterMotor motor, Vector3 velocity)
    {
        if (velocity.y > 0f && motor.isGrounded)
            motor.Motor.ForceUnground();

        motor.velocity = velocity;
    }

    public static void Shift(this CharacterMotor motor, Vector3 displacement)
    {
        if (displacement.y > 0f && motor.isGrounded)
            motor.Motor.ForceUnground();

        motor.rootMotion += displacement;
    }

    public static bool FallsUnderGravity(this CharacterBody body)
    {
        if (body.characterMotor)
            return body.characterMotor.useGravity;

        return body.rigidbody && body.rigidbody.useGravity;
    }

    public static Vector3 ShovePath(this CharacterBody body, Vector3 offset) => body.FallsUnderGravity()
        ? Vector3.ProjectOnPlane(offset, Vector3.up)
        : offset;

    public static Vector3 VelocityToReach(this CharacterBody body, Vector3 destination, float duration)
    {
        var gravity = body.FallsUnderGravity()
            ? Physics.gravity.y
            : 0f;

        return Trajectory.CalculateInitialVelocityFromTime(body.footPosition, destination, duration, gravity: gravity);
    }
}
