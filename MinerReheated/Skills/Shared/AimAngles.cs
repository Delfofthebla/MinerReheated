using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal static class AimAngles
{
    private static readonly float MinHorizontalSqrMagnitude = 0.0001f;

    public static float Yaw(Vector3 direction, float fallbackYaw)
    {
        var horizontal = Vector3.ProjectOnPlane(direction, Vector3.up);
        if (horizontal.sqrMagnitude < MinHorizontalSqrMagnitude)
            return fallbackYaw;

        return Mathf.Atan2(horizontal.x, horizontal.z) * Mathf.Rad2Deg;
    }

    public static float Pitch(Vector3 direction, float maxUpward, float maxDownward)
    {
        var pitch = Mathf.Asin(Mathf.Clamp(direction.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;

        return Mathf.Clamp(pitch, -maxDownward, maxUpward);
    }

    public static Vector3 Direction(float yaw, float pitch) => Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
}
