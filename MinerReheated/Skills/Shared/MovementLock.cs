using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal sealed class MovementLock(CharacterMotor motor, CharacterBody body, float walkSpeedCoefficient = 0f)
{
    private float _walkSpeedPenaltyBefore;
    private int _jumpCountBefore;

    public void Engage()
    {
        _walkSpeedPenaltyBefore = motor.walkSpeedPenaltyCoefficient;
        _jumpCountBefore = motor.jumpCount;

        motor.walkSpeedPenaltyCoefficient = walkSpeedCoefficient;
        Hold();
    }

    public void Hold() => motor.jumpCount = body.maxJumpCount;

    public void Release()
    {
        motor.walkSpeedPenaltyCoefficient = _walkSpeedPenaltyBefore;
        motor.jumpCount = motor.isGrounded
            ? 0
            : Mathf.Max(_jumpCountBefore, 1);
    }
}
