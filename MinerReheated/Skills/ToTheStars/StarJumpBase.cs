using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Patches;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.ToTheStars;

public abstract class StarJumpBase : ChainingSkillState, IDeferredHeatCost
{
    private static readonly float GroundClearance = 0.5f;
    private static readonly float MuzzleDrop = 1f;
    private static readonly float SmokeScale = 8f;
    private static readonly float FlashScale = 16f;
    private static readonly float MaxShotDistance = 300f;
    private static readonly Quaternion Downward = Quaternion.FromToRotation(Vector3.forward, Vector3.down);

    private float _shotDelay;
    private float _spread;
    private float? _chainedSpread;
    private float _launchStrengthPercent = 100f;
    private float _owedHeat;

    protected abstract int ShotCount { get; }
    protected abstract float DamagePercent { get; }
    protected virtual DamageTypeCombo ShotDamageType => DamageTypeCombo.GenericSpecial;

    // Override the basemod's input priority so that we can tweak how the hold behavior works.
    protected override InterruptPriority LockedInterruptPriority => InterruptPriority.Pain;

    protected override bool ContinuesCastWhileHeld => true;

    public void OweHeat(float amount) => _owedHeat = amount;

    public override void OnEnter()
    {
        var upwardSpeed = StarLaunch.UpwardSpeed(characterMotor);
        base.OnEnter();
        CharacterPassThroughPatch.Begin(characterMotor);

        PlayAnimation(MinerModel.FullBodyLayer, "ToTheStarsStart", "ToTheStars.playbackRate", 1f);

        if (sfxLocator && !string.IsNullOrEmpty(sfxLocator.jumpSound))
            Util.PlaySound(sfxLocator.jumpSound, gameObject);

        if (!isAuthority)
            return;

        var settings = MinerReheatedPlugin.Settings;
        _shotDelay = settings.ToTheStarsShotDelay.Value;
        _spread = _chainedSpread ?? settings.ToTheStarsRingRadius.Value;
        Launch(upwardSpeed);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!isAuthority || fixedAge < _shotDelay)
            return;

        FireShots();
        PayOwedHeat();
        FinishOrChain();
    }

    public override void ModifyNextState(EntityState nextState)
    {
        base.ModifyNextState(nextState);

        if (!ChainedIntoNext)
            return;

        var settings = MinerReheatedPlugin.Settings;
        var nextJump = (StarJumpBase)nextState;
        nextJump._chainedSpread = Percent.Of(_spread, 100f - settings.ToTheStarsChainedSpreadReductionPercent.Value);
        nextJump._launchStrengthPercent = Percent.Of(_launchStrengthPercent, settings.ToTheStarsChainedLaunchStrengthPercent.Value);
    }

    public override void OnExit()
    {
        CharacterPassThroughPatch.End(characterMotor);
        PlayAnimation(MinerModel.FullBodyLayer, "ToTheStarsEnd");
        base.OnExit();
    }

    private void FireShots()
    {
        var settings = MinerReheatedPlugin.Settings;
        var aimRay = GetAimRay();
        var yaw = AimAngles.Yaw(aimRay.direction, AimAngles.Yaw(characterDirection.forward, 0f));
        var tracerMuzzleIndex = GetModelChildLocator().FindChildIndex(MinerModel.Chest);
        var bulletAttack = new BulletAttack
        {
            owner = gameObject,
            weapon = gameObject,
            origin = aimRay.origin,
            procCoefficient = settings.ToTheStarsShotProcCoefficient.Value,
            isCrit = RollCrit(),
            maxDistance = MaxShotDistance,
            damageType = ShotDamageType,
        };

        var blast = new StarBlast(Percent.Of(damageStat, DamagePercent), settings.ToTheStarsBlastRadius.Value);

        new StarShots(bulletAttack, tracerMuzzleIndex, characterBody.IsScorching()).Fire(yaw, _spread, ShotCount, blast);
        SpawnMuzzleEffects(aimRay.origin + MuzzleDrop * Vector3.down);
    }

    private void PayOwedHeat()
    {
        if (_owedHeat > 0f && TryGetComponent<HeatController>(out var heat))
            heat.Spend(_owedHeat);
    }

    private void Launch(float upwardSpeed)
    {
        characterMotor.velocity *= Percent.Of(1f, MinerReheatedPlugin.Settings.ToTheStarsHorizontalSpeedKeptPercent.Value);
        characterMotor.rootMotion.y += GroundClearance;
        StarLaunch.Launch(characterMotor, upwardSpeed, _launchStrengthPercent);
    }

    private static void SpawnMuzzleEffects(Vector3 origin)
    {
        EffectManager.SpawnEffect(
            GameAssets.LoaderMuzzleflash,
            new EffectData { origin = origin, rotation = Downward, scale = SmokeScale, networkSoundEventIndex = NetworkSounds.StarShot.index },
            true);
        EffectManager.SpawnEffect(GameAssets.FireMuzzleflash, new EffectData { origin = origin, rotation = Downward, scale = FlashScale }, true);
    }
}
