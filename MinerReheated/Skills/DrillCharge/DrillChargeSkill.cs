using System.Collections.Generic;
using System.Linq;
using EntityStates;
using EntityStates.Loader;
using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Heat.Visuals;
using MinerReheated.Patches;
using MinerReheated.Skills.Shared;
using R2API;
using RoR2;
using UnityEngine;
using MinerAssets = DiggerPlugin.Assets;

namespace MinerReheated.Skills.DrillCharge;

public class DrillChargeSkill : ChainingSkillState
{
    internal static readonly float PulseInterval = 0.2f;
    internal static readonly float ScorchingHeatCost = 5f;

    private static readonly int PulsesPerRev = 3;
    private static readonly float TicksPerSecond = 7f;
    private static readonly float TapDuration = 0.4f;
    private static readonly float HitStopDuration = 0.12f;
    private static readonly float HitStopPace = 0.1f;
    private static readonly float PushGather = 0.3f;
    private static readonly float MinimumCarryTime = 0.05f;
    private static readonly float FinalPushDistance = 10f;
    private static readonly float FinalPushAirTime = 0.5f;
    private static readonly float FullRecoilSpeed = 8f;
    private static readonly float RecoilDuration = 0.1f;
    private static readonly float ExitSpeedMultiplier = 0.4f;
    private static readonly float ShakeFrequency = 25f;
    private static readonly float ShakeDuration = 0.15f;
    private static readonly float ShakeRadius = 10f;
    private static readonly float AuraAlpha = 15f;
    private static readonly float AuraFadeDuration = 0.4f;

    private readonly List<HealthComponent> _caught = [];

    private float _yaw;
    private float _pitch;
    private float _maxUpwardAngle;
    private float _maxDownwardAngle;
    private float _dashSpeed;
    private float _gravityScaleBefore;
    private float _pulseTimer;
    private float _tickInterval;
    private float _tickTimer;
    private float _dragShare = 1f;
    private float _hitStopTimeLeft;
    private float _recoilTimeLeft;
    private float _recoilWeight;
    private int _pulsesStarted;
    private bool _pulseLanded;
    private OverlapAttack _drill;
    private OverlapAttack _pulseCheck;
    private OverlapAttack _contactCheck;
    private MovementLock _movementLock;
    private Animator _animator;
    private ParticleSystem _drillParticles;
    private TemporaryOverlayInstance _aura;
    private DrillMotion _motion;
    private HeatController _heat;

    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Pain;

    private Vector3 Direction => AimAngles.Direction(_yaw, _pitch);

    private float Pace => _hitStopTimeLeft > 0f
        ? HitStopPace
        : 1f;

    private float CurrentSpeed => _dashSpeed * Pace * _dragShare;

    private float RecoilSpeed => _recoilTimeLeft > 0f
        ? FullRecoilSpeed * _recoilWeight * _recoilTimeLeft / RecoilDuration
        : 0f;

    private Vector3 DashVelocity => CurrentSpeed * Direction;

    private static float HeatDrain => MinerReheatedPlugin.Settings.DrillChargeHeatDrain.Value;

    private bool HasHeatLeft => _heat && _heat.Heat > 0f;

    private bool PastTheTap => _pulsesStarted > 1;

    private IEnumerable<HealthComponent> CarriedEnemies => _caught.Where(enemy => enemy && enemy.alive && enemy.body);

    public override void OnEnter()
    {
        base.OnEnter();
        _animator = GetModelAnimator();
        _motion = GetComponent<DrillMotion>();
        _heat = GetComponent<HeatController>();

        var settings = MinerReheatedPlugin.Settings;
        _maxUpwardAngle = settings.DrillChargeMaxUpwardAngle.Value;
        _maxDownwardAngle = settings.DrillChargeMaxDownwardAngle.Value;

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

    private float ClampedPitch(Vector3 direction) => AimAngles.Pitch(direction, _maxUpwardAngle, _maxDownwardAngle);

    private void Steer(float deltaTime)
    {
        var aimDirection = GetAimRay().direction;
        var maxTurn = MinerReheatedPlugin.Settings.DrillChargeTurnRate.Value * deltaTime;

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

        TakeOverMotor(settings.DrillChargeGravityPercent.Value);
        _dashSpeed = settings.DrillChargeDashSpeed.Value * MovementSpeedMultiplier();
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
            pushAwayForce = 0f,
        };
        _drill.AddModdedDamageType(Ministun.Type);

        _pulseCheck = HitCheck(MinerModel.CrushHitBoxGroup, CatchHits);
        _contactCheck = HitCheck(SkillHitBoxes.DrillCharge, DragOnContact);

        StartPulse(TapDuration);
    }

    private OverlapAttack HitCheck(string hitBoxGroupName, OverlapAttack.ModifyOverlapInfoCallback onHits) => new()
    {
        attacker = gameObject,
        inflictor = gameObject,
        teamIndex = GetTeam(),
        hitBoxGroup = FindHitBoxGroup(hitBoxGroupName),
        modifyOutgoingOverlapInfoCallback = onHits,
    };

    private void Dash(float deltaTime)
    {
        if (outer.HasPendingState())
            return;

        _pulseTimer -= deltaTime * Pace;
        _hitStopTimeLeft -= deltaTime;
        _recoilTimeLeft -= deltaTime;

        if (PastTheTap && _heat)
            _heat.Spend(HeatDrain * deltaTime);

        if (_pulseTimer <= 0f && !TryKeepDrilling())
        {
            EndDash();
            return;
        }

        _pulseCheck.Fire();
        _contactCheck.Fire();
        HoldMotor();
        characterMotor.Shift((CurrentSpeed - RecoilSpeed) * deltaTime * Direction);

        if (PastTheTap)
            TickDamage(deltaTime);
        else
            _drill.Fire();
    }

    private void TickDamage(float deltaTime)
    {
        _tickTimer -= deltaTime;

        while (_tickTimer <= 0f)
        {
            _tickTimer += _tickInterval;
            _drill.ResetIgnoredHealthComponents();
            _drill.isCrit = RollCrit();
            _drill.Fire();
        }
    }

    private void TakeOverMotor(float gravityPercent)
    {
        _gravityScaleBefore = characterMotor.gravityScale;
        _movementLock = new MovementLock(characterMotor, characterBody);

        characterMotor.gravityScale = Percent.Of(1f, gravityPercent);
        _movementLock.Engage();
    }

    private void HoldMotor()
    {
        _movementLock.Hold();

        if (_hitStopTimeLeft > 0f)
            characterMotor.velocity = Vector3.zero;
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
        _pulseCheck.ResetIgnoredHealthComponents();
        _contactCheck.ResetIgnoredHealthComponents();
        _caught.Clear();
        _dragShare = 1f;
        _pulseLanded = false;
    }

    private void EndDash()
    {
        ThrowCaught();
        SkillRecovery.Begin<DrillRecovery>(outer, activatorSkillSlot);
    }

    private void LandPulse()
    {
        var weight = 1f - _dragShare;

        _pulseLanded = true;
        _hitStopTimeLeft = HitStopDuration;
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

    private void CatchHits(List<OverlapAttack.OverlapInfo> hitList)
    {
        foreach (var hit in hitList)
        {
            _caught.Add(hit.hurtBox.healthComponent);
            ShowImpact(hit);
        }

        SendCarryOrders();
        hitList.Clear();
    }

    private void DragOnContact(List<OverlapAttack.OverlapInfo> hitList)
    {
        foreach (var hit in hitList)
            _dragShare = Mathf.Min(_dragShare, BodySize.SpeedShare(hit.hurtBox.healthComponent.body));

        if (!_pulseLanded)
            LandPulse();

        SendCarryOrders();
        hitList.Clear();
    }

    private void SendCarryOrders()
    {
        var dashTime = Mathf.Max(_pulseTimer, MinimumCarryTime);
        var carryTime = RealTimeOf(dashTime);

        Carry.Send(CarriedEnemies.Select(enemy => CarryOrder.Toward(enemy, GatheredSpot(enemy, Lead(enemy, dashTime)), carryTime)).ToList());
    }

    private Vector3 Lead(HealthComponent enemy, float dashTime) => _dashSpeed * Mathf.Min(_dragShare, BodySize.SpeedShare(enemy.body)) * dashTime * Direction;

    private static void ShowImpact(OverlapAttack.OverlapInfo hit)
    {
        var effect = new EffectData
        {
            origin = hit.hitPosition,
            rotation = Util.QuaternionSafeLookRotation(-hit.pushDirection),
            networkSoundEventIndex = MinerAssets.pickHitEventDef.index,
        };

        effect.SetHurtBoxReference(hit.hurtBox);
        EffectManager.SpawnEffect(LoaderMeleeAttack.overchargeImpactEffectPrefab, effect, true);
    }

    private void ThrowCaught()
    {
        var lead = FinalPushDistance * AimAngles.Direction(_yaw, 0f);

        Carry.Send(CarriedEnemies.Select(enemy => CarryOrder.Shove(enemy, GatheredSpot(enemy, lead), FinalPushAirTime)).ToList());
    }

    private Vector3 GatheredSpot(HealthComponent enemy, Vector3 lead) => Vector3.Lerp(enemy.body.footPosition, characterBody.footPosition, PushGather) + lead;

    private float RealTimeOf(float dashTime)
    {
        var hitStopLeft = Mathf.Max(0f, _hitStopTimeLeft);

        if (dashTime <= hitStopLeft * HitStopPace)
            return dashTime / HitStopPace;

        return dashTime + hitStopLeft * (1f - HitStopPace);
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
