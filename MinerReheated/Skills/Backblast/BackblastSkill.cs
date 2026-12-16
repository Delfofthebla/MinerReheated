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

    private static readonly float ExitSpeedMultiplier = 0.1f;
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

    private static float LaunchSpeed => MinerReheatedPlugin.Settings.BackblastLaunchSpeed.Value;
    private static float HoldDuration => MinerReheatedPlugin.Settings.BackblastHoldDuration.Value;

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

        if (fixedAge >= _holdDuration || !IsKeyDownAuthority())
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
        var settings = MinerReheatedPlugin.Settings;
        var backward = -aimDirection;
        var maxDownwardAngle = characterMotor.isGrounded ? 0f : settings.BackblastMaxDownwardAngle.Value;

        _yaw = AimAngles.Yaw(backward, AimAngles.Yaw(-characterDirection.forward, 0f));
        _pitch = AimAngles.Pitch(backward, settings.BackblastMaxUpwardAngle.Value, maxDownwardAngle);
    }

    private void SkidOnLanding(ref CharacterMotor.HitGroundInfo hitGround) => _travelVelocity = LaunchSpeed * LevelDirection;

    private void Blast(Vector3 origin)
    {
        var settings = MinerReheatedPlugin.Settings;
        var launchDirection = LaunchDirection;
        var scorching = characterBody.IsScorching();
        var position = origin - BlastOffset * launchDirection;
        var damagePercent = scorching ? settings.BackblastScorchingDamage.Value : settings.BackblastDamage.Value;
        _holdDuration = scorching ? settings.BackblastScorchingHoldDuration.Value : HoldDuration;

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
        ShoveEnemies(position, Percent.Of(LaunchSpeed, settings.BackblastPushStrengthPercent.Value));
    }

    private IEnumerable<HurtBox> FindTargets(Vector3 origin, Vector3 blastDirection)
    {
        var settings = MinerReheatedPlugin.Settings;
        var team = GetTeam();
        var search = new BullseyeSearch
        {
            teamMaskFilter = TeamMask.all,
            searchOrigin = origin - settings.BackblastReachBehind.Value * blastDirection,
            searchDirection = blastDirection,
            maxAngleFilter = HalfSphereAngle,
            maxDistanceFilter = settings.BackblastRadius.Value,
            sortMode = BullseyeSearch.SortMode.None,
            filterByLoS = false,
        };

        search.RefreshCandidates();
        search.FilterOutGameObject(gameObject);

        return search.GetResults().Where(Util.IsValid).Distinct(new HurtBox.EntityEqualityComparer()).Where(hurtBox => FriendlyFireManager.ShouldSplashHitProceed(hurtBox.healthComponent, team));
    }

    private void ShoveEnemies(Vector3 blastPosition, float shoveSpeed)
    {
        if (shoveSpeed <= 0f)
            return;

        var push = shoveSpeed * HoldDuration * ShoveDirection;
        var enemies = _hits.Select(hit => hit.hurtBox.healthComponent);

        Carry.Send(enemies.Select(enemy => CarryOrder.Shove(enemy, PileSpot(enemy.body, blastPosition, push), HoldDuration) with { ExitSpeedShare = ExitSpeedMultiplier }).ToList());
    }

    private static Vector3 PileSpot(CharacterBody enemy, Vector3 blastPosition, Vector3 push) => Vector3.Lerp(enemy.footPosition, blastPosition, PileGather) + push;
}
