using System.Collections.Generic;
using System.Linq;
using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;
using MinerPlugin = DiggerPlugin.DiggerPlugin;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.Backblast;

public class BackblastSkill : BaseSkillState
{
    internal static readonly float InvincibilityLinger = 0.08f;

    private static readonly float LaunchSpeed = 60f;
    private static readonly float HoldDuration = 0.35f;
    private static readonly float ScorchingHoldDuration = 0.45f;
    private static readonly float MaxUpwardAngle = 45f;
    private static readonly float MaxDownwardAngle = 45f;
    private static readonly float Radius = 14f;
    private static readonly float ReachBehind = 2f;
    private static readonly float PushDistance = 10.5f;
    private static readonly float ExitSpeedMultiplier = 0.1f;
    private static readonly float MinimumLaunchDuration = 0.2f;
    private static readonly float AimModeDuration = 0.6f;
    private static readonly float BlastOffset = 2f;
    private static readonly float HalfSphereAngle = 90f;
    private static readonly float ProcCoefficient = 1f;
    private static readonly float PileGather = 0.5f;
    private static readonly float EffectScale = 15f;
    private static readonly float UpwardAngle = 60f;
    private static readonly float DownwardAngle = 120f;

    private float _yaw;
    private float _pitch;
    private float _holdDuration;
    private Vector3 _travelVelocity;
    private BlastAttack _blast;
    private BlastAttack.HitPoint[] _hits;
    private MovementLock _movementLock;

    private Vector3 LaunchDirection => AimAngles.Direction(_yaw, _pitch);
    private Vector3 LevelDirection => AimAngles.Direction(_yaw, 0f);
    private Vector3 ShoveDirection => -LevelDirection;

    public override void OnEnter()
    {
        base.OnEnter();
        var aimRay = GetAimRay();
        AimLaunch(aimRay.direction);

        Util.PlaySound(MinerSounds.Backblast, gameObject);
        StartAimMode(AimModeDuration, true);
        characterMotor.disableAirControlUntilCollision = false;
        PlayAnimation(MinerModel.FullBodyLayer, AnimationFor(LaunchDirection));
        Invincibility.Grant(characterBody);

        if (!isAuthority)
            return;

        _movementLock = new MovementLock(characterMotor, characterBody);
        _movementLock.Engage();
        characterMotor.onHitGroundAuthority += SkidOnLanding;
        Blast(aimRay.origin);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!isAuthority)
            return;

        _movementLock.Hold();
        characterMotor.Shift(GetDeltaTime() * _travelVelocity);

        if (fixedAge >= _holdDuration || (fixedAge >= MinimumLaunchDuration && !IsKeyDownAuthority()))
            SkillRecovery.Begin<BackblastRecovery>(outer, activatorSkillSlot);
    }

    public override void OnExit()
    {
        Invincibility.Revoke(characterBody, InvincibilityLinger);

        if (isAuthority)
        {
            characterMotor.velocity = ExitSpeedMultiplier * (characterMotor.velocity + _travelVelocity);
            _blast.HandleHits(_hits);
            characterMotor.onHitGroundAuthority -= SkidOnLanding;
            _movementLock.Release();
        }

        base.OnExit();
    }

    public override InterruptPriority GetMinimumInterruptPriority() => InterruptPriority.Pain;

    private static string AnimationFor(Vector3 launchDirection)
    {
        var angleFromUp = Vector3.Angle(Vector3.up, launchDirection);

        if (angleFromUp < UpwardAngle)
            return "BackblastUp";

        if (angleFromUp > DownwardAngle)
            return "BackblastDown";

        return "Backblast";
    }

    private void AimLaunch(Vector3 aimDirection)
    {
        var backward = -aimDirection;
        var maxDownwardAngle = characterMotor.isGrounded ? 0f : MaxDownwardAngle;

        _yaw = AimAngles.Yaw(backward, AimAngles.Yaw(-characterDirection.forward, 0f));
        _pitch = AimAngles.Pitch(backward, MaxUpwardAngle, maxDownwardAngle);
    }

    private void SkidOnLanding(ref CharacterMotor.HitGroundInfo hitGround) => _travelVelocity = LaunchSpeed * LevelDirection;

    private void Blast(Vector3 origin)
    {
        var settings = MinerReheatedPlugin.Settings;
        var launchDirection = LaunchDirection;
        var scorching = characterBody.IsScorching();
        var position = origin - BlastOffset * launchDirection;
        var damagePercent = scorching ? settings.BackblastScorchingDamage.Value : settings.BackblastDamage.Value;
        _holdDuration = scorching ? ScorchingHoldDuration : HoldDuration;

        _blast = new BlastAttack
        {
            attacker = gameObject,
            teamIndex = GetTeam(),
            position = position,
            baseDamage = Percent.Of(damageStat, damagePercent),
            crit = RollCrit(),
            procCoefficient = ProcCoefficient,
            falloffModel = BlastAttack.FalloffModel.None,
            damageType = DamageTypeCombo.GenericUtility | DamageType.Stun1s,
        };

        _hits = FindTargets(origin, -launchDirection).Select(hurtBox => new BlastAttack.HitPoint { hurtBox = hurtBox, hitPosition = hurtBox.transform.position }).ToArray();

        EffectManager.SpawnEffect(MinerPlugin.backblastEffect, new EffectData { origin = position, scale = EffectScale }, true);

        var launch = LaunchSpeed * launchDirection;
        _travelVelocity = Vector3.ProjectOnPlane(launch, Vector3.up);
        characterMotor.Propel(launch - _travelVelocity);
        ShoveEnemies(position);
    }

    private IEnumerable<HurtBox> FindTargets(Vector3 origin, Vector3 blastDirection)
    {
        var team = GetTeam();
        var search = new BullseyeSearch
        {
            teamMaskFilter = TeamMask.all,
            searchOrigin = origin - ReachBehind * blastDirection,
            searchDirection = blastDirection,
            maxAngleFilter = HalfSphereAngle,
            maxDistanceFilter = Radius,
            sortMode = BullseyeSearch.SortMode.None,
            filterByLoS = false,
        };

        search.RefreshCandidates();
        search.FilterOutGameObject(gameObject);

        return search.GetResults().Where(Util.IsValid).Distinct(new HurtBox.EntityEqualityComparer()).Where(hurtBox => FriendlyFireManager.ShouldSplashHitProceed(hurtBox.healthComponent, team));
    }

    private void ShoveEnemies(Vector3 blastPosition)
    {
        var push = PushDistance * ShoveDirection;
        var enemies = _hits.Select(hit => hit.hurtBox.healthComponent).Where(enemy => BodySize.IsMovable(enemy.body));

        Carry.Send(enemies.Select(enemy => ShoveOrder(enemy, blastPosition, push)));
    }

    private static CarryOrder ShoveOrder(HealthComponent enemy, Vector3 blastPosition, Vector3 push)
    {
        var body = enemy.body;
        var travel = body.ShovePath(PileSpot(body, blastPosition, push) - body.footPosition);

        return CarryOrder.Toward(enemy, body.footPosition + BodySize.SpeedShare(body) * travel, HoldDuration) with { ExitSpeedShare = ExitSpeedMultiplier };
    }

    private static Vector3 PileSpot(CharacterBody enemy, Vector3 blastPosition, Vector3 push) => Vector3.Lerp(enemy.footPosition, blastPosition, PileGather) + push;
}
