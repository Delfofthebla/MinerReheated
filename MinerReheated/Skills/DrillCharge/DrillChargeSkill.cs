using System.Collections.Generic;
using EntityStates;
using EntityStates.Loader;
using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Heat.Visuals;
using MinerReheated.Patches;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;
using MinerAssets = DiggerPlugin.Assets;

namespace MinerReheated.Skills.DrillCharge;

public class DrillChargeSkill : ChainingSkillState
{
    internal static readonly float ScorchingHeatCost = 5f;

    private static readonly float DashSpeed = 55f;
    private static readonly float TurnRate = 50f;
    private static readonly float MaxUpwardAngle = 35f;
    private static readonly float MaxDownwardAngle = 45f;
    private static readonly float HeatDrain = 50f;
    private static readonly float PulseInterval = 0.2f;
    private static readonly int PulsesPerRev = 3;
    private static readonly float TicksPerSecond = 7f;
    private static readonly float TapDuration = 0.4f;
    private static readonly float HitPauseDuration = 0.0833f;
    private static readonly float HitPausePace = 0.1f;
    private static readonly float PullPerPulse = 0.3f;
    private static readonly float GroundedLiftSpeed = 6f;
    private static readonly float FullRecoilSpeed = 8f;
    private static readonly float RecoilDuration = 0.1f;
    private static readonly float ExitSpeedMultiplier = 0.4f;
    private static readonly float ShakeFrequency = 25f;
    private static readonly float ShakeDuration = 0.15f;
    private static readonly float ShakeRadius = 10f;
    private static readonly float AuraAlpha = 15f;
    private static readonly float AuraFadeDuration = 0.4f;

    private float _yaw;
    private float _pitch;
    private float _dashSpeed;
    private float _gravityScaleBefore;
    private float _pulseTimer;
    private float _tickInterval;
    private float _tickTimer;
    private float _dragShare = 1f;
    private float _hitPauseTimeLeft;
    private float _recoilTimeLeft;
    private float _recoilWeight;
    private int _pulsesStarted;
    private bool _pulseLanded;
    private OverlapAttack _drill;
    private OverlapAttack _contactCheck;
    private MovementLock _movementLock;
    private Animator _animator;
    private ParticleSystem _drillParticles;
    private TemporaryOverlayInstance _aura;
    private DrillMotion _motion;
    private HeatController _heat;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Pain;

    private Vector3 Direction => AimAngles.Direction(_yaw, _pitch);

    private float HitPause => HitPauseDuration / attackSpeedStat;

    private float Pace => _hitPauseTimeLeft > 0f
        ? HitPausePace
        : 1f;

    private float RecoilSpeed => _recoilTimeLeft > 0f
        ? FullRecoilSpeed * _recoilWeight * _recoilTimeLeft / RecoilDuration
        : 0f;

    private Vector3 DashVelocity => _dashSpeed * Pace * _dragShare * Direction;

    private bool HasHeatLeft => _heat && _heat.Heat > 0f;

    private bool PastTheTap => _pulsesStarted > 1;

    public override void OnEnter()
    {
        base.OnEnter();
        _animator = GetModelAnimator();
        _motion = GetComponent<DrillMotion>();
        _heat = GetComponent<HeatController>();

        var aimDirection = GetAimRay().direction;
        _yaw = AimAngles.Yaw(aimDirection, AimAngles.Yaw(characterDirection.forward, 0f));
        _pitch = ClampedPitch(aimDirection);

        characterMotor.disableAirControlUntilCollision = false;
        CharacterPassThroughPatch.Begin(characterMotor);
        _drillParticles = GetModelChildLocator().FindParticles(MinerModel.DrillParticles);
        _drillParticles.Play();
        _aura = FireOverlay.Hold(GetModelTransform(), AuraAlpha);

        PlayAnimation(MinerModel.FullBodyLayer, "DrillCharge");
        _motion.Begin();
        ShowDirection();
        Invincibility.Grant(characterBody);

        if (isAuthority)
            BeginDash();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        var deltaTime = GetDeltaTime();
        Steer(deltaTime);
        KeepDrillParticlesPlaying();

        if (isAuthority)
            Dash(deltaTime);
    }

    public override void OnExit()
    {
        Invincibility.Revoke(characterBody);
        CharacterPassThroughPatch.End(characterMotor);
        StopDrilling();

        if (isAuthority)
            ReleaseMotor();

        base.OnExit();
    }

    private static float ClampedPitch(Vector3 direction) => AimAngles.Pitch(direction, MaxUpwardAngle, MaxDownwardAngle);

    private void Steer(float deltaTime)
    {
        var aimDirection = GetAimRay().direction;
        var maxTurn = TurnRate * deltaTime;

        _yaw = Mathf.MoveTowardsAngle(_yaw, AimAngles.Yaw(aimDirection, _yaw), maxTurn);
        _pitch = Mathf.MoveTowards(_pitch, ClampedPitch(aimDirection), maxTurn);
        ShowDirection();
    }

    private void KeepDrillParticlesPlaying()
    {
        if (!_drillParticles.isPlaying)
            _drillParticles.Play();
    }

    private void ShowDirection()
    {
        _animator.SetFloat(MinerModel.DrillAngle, Direction.y);
        _motion.Aim(Direction);

        if (isAuthority)
            characterDirection.forward = AimAngles.Direction(_yaw, 0f);
    }

    private void BeginDash()
    {
        var settings = MinerReheatedPlugin.Settings;

        TakeOverMotor();
        _dashSpeed = DashSpeed * MovementSpeedMultiplier();
        _tickInterval = 1f / (TicksPerSecond * attackSpeedStat);

        _drill = new OverlapAttack
        {
            attacker = gameObject,
            inflictor = gameObject,
            teamIndex = GetTeam(),
            damage = Percent.Of(damageStat, settings.DrillChargeTapDamage.Value),
            procCoefficient = settings.DrillChargeProcCoefficient.Value,
            isCrit = RollCrit(),
            hitBoxGroup = FindHitBoxGroup(MinerModel.CrushHitBoxGroup),
            damageType = DamageTypeCombo.GenericSecondary,
            hitEffectPrefab = LoaderMeleeAttack.overchargeImpactEffectPrefab,
            impactSound = MinerAssets.pickHitEventDef.index,
            pushAwayForce = 1f,
            physForceFlags = PhysForceFlags.massIsOne | PhysForceFlags.doNotExceed,
            modifyOutgoingOverlapInfoCallback = PushHits,
        };

        _contactCheck = new OverlapAttack
        {
            attacker = gameObject,
            inflictor = gameObject,
            teamIndex = GetTeam(),
            hitBoxGroup = FindHitBoxGroup(SkillHitBoxes.DrillCharge),
            modifyOutgoingOverlapInfoCallback = DragOnContact,
        };

        StartPulse(TapDuration);
    }

    private void Dash(float deltaTime)
    {
        if (outer.HasPendingState())
            return;

        _recoilTimeLeft -= deltaTime;

        if (PastTheTap && _heat)
            _heat.Spend(HeatDrain * deltaTime);

        if (_pulseTimer <= 0f && !TryKeepDrilling())
        {
            EndDash();
            return;
        }

        _contactCheck.Fire();

        if (PastTheTap)
            TickDamage(deltaTime);
        else
            FireDrill();

        var dashTime = DashTimeOf(deltaTime, _hitPauseTimeLeft);
        _pulseTimer -= dashTime;
        HoldMotor();
        characterMotor.Shift((_dashSpeed * _dragShare * dashTime - RecoilSpeed * deltaTime) * Direction);
        _hitPauseTimeLeft -= deltaTime;
    }

    private void TickDamage(float deltaTime)
    {
        _tickTimer -= deltaTime;

        while (_tickTimer <= 0f)
        {
            _tickTimer += _tickInterval;
            _drill.ResetIgnoredHealthComponents();
            _drill.isCrit = RollCrit();
            FireDrill();
        }
    }

    private void FireDrill()
    {
        if (_drill.Fire())
            _hitPauseTimeLeft = HitPause;
    }

    private void PushHits(List<OverlapAttack.OverlapInfo> hitList)
    {
        var pushTime = Mathf.Max(TimeToNextPush(), Time.fixedDeltaTime);
        var lead = _dashSpeed * DashTimeOf(pushTime, HitPause) * Direction;
        var pull = 1f - Mathf.Pow(1f - PullPerPulse, pushTime / PulseInterval);

        for (var i = 0; i < hitList.Count; i++)
        {
            var hit = hitList[i];
            hit.pushDirection = Push(hit.hurtBox.healthComponent.body, lead, pull, pushTime);
            hitList[i] = hit;
        }
    }

    private float TimeToNextPush() => PastTheTap
        ? _tickTimer
        : RealTimeOf(_pulseTimer, HitPause) + _tickInterval;

    private Vector3 Push(CharacterBody enemy, Vector3 lead, float pull, float pushTime)
    {
        if (!BodySize.IsMovable(enemy))
            return Vector3.zero;

        var share = BodySize.SpeedShare(enemy);
        var foot = enemy.footPosition;
        var destination = foot + Mathf.Min(_dragShare, share) * lead + share * pull * (characterBody.footPosition - foot);

        return AllowForBraking(enemy, enemy.VelocityToReach(destination, pushTime), pushTime);
    }

    private static Vector3 AllowForBraking(CharacterBody enemy, Vector3 velocity, float pushTime)
    {
        var motor = enemy.characterMotor;
        var braking = enemy.acceleration;
        var braked = velocity;

        if (motor)
        {
            if (!motor.isGrounded || velocity.y >= GroundedLiftSpeed)
                braking *= motor.airControl;

            if (!motor.isFlying)
                braked = Vector3.ProjectOnPlane(velocity, Vector3.up);
        }

        var speed = braked.magnitude;
        var startSpeed = speed >= braking * pushTime / 2f
            ? speed + braking * pushTime / 2f
            : Mathf.Sqrt(2f * braking * speed * pushTime);

        return velocity + (startSpeed - speed) * braked.normalized;
    }

    private static float DashTimeOf(float realTime, float hitPause) => realTime - (1f - HitPausePace) * Mathf.Clamp(hitPause, 0f, realTime);

    private static float RealTimeOf(float dashTime, float hitPause)
    {
        if (dashTime <= hitPause * HitPausePace)
            return dashTime / HitPausePace;

        return dashTime + hitPause * (1f - HitPausePace);
    }

    private void TakeOverMotor()
    {
        _gravityScaleBefore = characterMotor.gravityScale;
        _movementLock = new MovementLock(characterMotor, characterBody);

        characterMotor.velocity = Vector3.zero;
        _movementLock.Engage();
    }

    private void HoldMotor()
    {
        _movementLock.Hold();
        characterMotor.gravityScale = _pulseLanded ? 0f : _gravityScaleBefore;

        if (_hitPauseTimeLeft > 0f)
            characterMotor.velocity = Vector3.zero;
        else if (_pulseLanded)
            characterMotor.velocity.y = 0f;
    }

    private void ReleaseMotor()
    {
        characterMotor.gravityScale = _gravityScaleBefore;
        _movementLock.Release();
    }

    private bool TryKeepDrilling()
    {
        if (!IsKeyDownAuthority() || !HasHeatLeft)
            return false;

        if (!PastTheTap)
        {
            _drill.damage = Percent.Of(damageStat, MinerReheatedPlugin.Settings.DrillChargeDamage.Value);
            _tickTimer = _tickInterval;
        }

        StartPulse(PulseInterval);

        return true;
    }

    private void StartPulse(float duration)
    {
        if (_pulsesStarted % PulsesPerRev == 0)
            DrillCues.Rev(gameObject);

        _pulseTimer += duration;
        _pulsesStarted++;
        _contactCheck.ResetIgnoredHealthComponents();
        _dragShare = 1f;
        _pulseLanded = false;
    }

    private void EndDash() => SkillRecovery.Begin<DrillRecovery>(outer, activatorSkillSlot);

    private void LandPulse()
    {
        var weight = 1f - _dragShare;

        _pulseLanded = true;
        _recoilTimeLeft = RecoilDuration;
        _recoilWeight = weight;

        if (characterBody.isPlayerControlled)
            ShakeCamera(weight);

        DrillCues.Impact(gameObject, weight);
    }

    private void ShakeCamera(float weight)
    {
        var amplitude = MinerReheatedPlugin.Settings.DrillChargeScreenShakeStrength.Value * weight;
        if (amplitude <= 0f)
            return;

        var wave = new Wave { amplitude = amplitude, frequency = ShakeFrequency };
        ShakeEmitter.CreateSimpleShakeEmitter(transform.position, wave, ShakeDuration, ShakeRadius, true);
    }

    private void DragOnContact(List<OverlapAttack.OverlapInfo> hitList)
    {
        foreach (var hit in hitList)
            _dragShare = Mathf.Min(_dragShare, BodySize.SpeedShare(hit.hurtBox.healthComponent.body));

        if (!_pulseLanded)
            LandPulse();

        hitList.Clear();
    }

    private void StopDrilling()
    {
        if (!characterMotor.disableAirControlUntilCollision)
            characterMotor.velocity = Vector3.ClampMagnitude(ExitSpeedMultiplier * (characterMotor.velocity + DashVelocity), characterBody.moveSpeed);

        MinerModel.PlayDrillExit(this);
        _motion.End();
        FadeAura();
    }

    private void FadeAura()
    {
        if (_aura != null)
            FireOverlay.Remove(_aura);

        FireOverlay.FadeOut(GetModelTransform(), AuraFadeDuration, AuraAlpha);
    }

    private float MovementSpeedMultiplier()
    {
        var sprintMultiplier = characterBody.isSprinting ? characterBody.sprintingSpeedMultiplier : 1f;

        return Mathf.Max(1f, characterBody.moveSpeed / sprintMultiplier / characterBody.baseMoveSpeed);
    }
}
