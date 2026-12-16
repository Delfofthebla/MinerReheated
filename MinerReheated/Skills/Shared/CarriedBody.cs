using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal sealed class CarriedBody : MonoBehaviour
{
    private HealthComponent _health;
    private IPhysMotor _motor;
    private Vector3 _velocity;
    private float _timeLeft;
    private float _exitSpeedShare;

    public static void Hold(CarryOrder order)
    {
        var target = order.Target;
        if (!target.TryGetComponent<CarriedBody>(out var carried))
        {
            if (order.Duration <= 0f || !Util.HasEffectiveAuthority(target.gameObject) || !CanCarry(target.body))
                return;

            carried = target.gameObject.AddComponent<CarriedBody>();
        }

        carried._velocity = order.Velocity;
        carried._timeLeft = order.Duration;
        carried._exitSpeedShare = order.ExitSpeedShare;
        carried.enabled = order.Duration > 0f;
    }

    public static bool CanCarry(CharacterBody body)
        => body.TryGetComponent<IPhysMotor>(out _)
            && !body.TryGetComponent<WormBodyPositions2>(out _)
            && !body.bodyFlags.HasFlag(CharacterBody.BodyFlags.Unmovable)
            && !body.healthComponent.IsImmuneToPhysicsForces();

    private void Awake()
    {
        _health = GetComponent<HealthComponent>();
        _motor = GetComponent<IPhysMotor>();
    }

    private void FixedUpdate()
    {
        _timeLeft -= Time.fixedDeltaTime;

        if (!CanMove())
        {
            enabled = false;
            return;
        }

        if (_timeLeft <= 0f)
        {
            Move(_exitSpeedShare * _velocity);
            enabled = false;
            return;
        }

        Move(_velocity);
    }

    private void Move(Vector3 velocity) => _motor.velocityAuthority = _health.body.FallsUnderGravity()
        ? new Vector3(velocity.x, _motor.velocityAuthority.y, velocity.z)
        : velocity;

    private bool CanMove() => _health.alive && CanCarry(_health.body);
}
