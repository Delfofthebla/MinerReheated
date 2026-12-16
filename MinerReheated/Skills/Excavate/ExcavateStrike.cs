using EntityStates;
using EntityStates.Merc;
using MinerReheated.Heat;
using R2API;
using RoR2;
using UnityEngine;
using MinerAssets = DiggerPlugin.Assets;

namespace MinerReheated.Skills.Excavate;

public abstract class ExcavateStrike : BaseSkillState
{
    public static readonly float HeatPerHit = 15f;

    protected static readonly float CrossfadeDuration = 0.05f;

    private static readonly float StrikeDuration = 0.71f;
    private static readonly float AimModePadding = 0.5f;
    private static readonly float HitPauseScale = 0.6f;
    private static readonly float ProcCoefficient = 1f;
    private static readonly float AirHitHop = 5f;

    private float _duration;
    private float _hitPauseTimer;
    private bool _inHitPause;
    private bool _hasPlayedSound;
    private bool _hasSwung;
    private bool _hasConnected;
    private OverlapAttack _attack;
    private Animator _animator;
    private HitStopCachedState _hitStopCachedState;

    protected abstract float DamagePercent { get; }
    protected abstract float SoundTime { get; }
    protected abstract float AttackStartTime { get; }
    protected abstract float AttackEndTime { get; }
    protected abstract float RecoilAmplitude { get; }
    protected abstract string SwingSound { get; }
    protected abstract GameObject HitEffect { get; }
    protected abstract string HitBoxGroupName { get; }

    public override void OnEnter()
    {
        base.OnEnter();

        _duration = StrikeDuration / attackSpeedStat;
        _animator = GetModelAnimator();

        StartAimMode(AimModePadding + _duration);
        _animator.SetFloat(ExcavateAnimations.PlaybackRate, attackSpeedStat);
        PlayStrikeAnimation();

        _attack = CreateAttack(DamagePercent, ProcCoefficient);
        _attack.AddModdedDamageType(Stagger.Type);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (_inHitPause)
            UpdateHitPause(GetDeltaTime());

        if (!_hasPlayedSound && fixedAge >= SoundTime / attackSpeedStat)
            PlaySwingSound();

        if (fixedAge >= AttackStartTime / attackSpeedStat && (!_hasSwung || fixedAge <= AttackEndTime / attackSpeedStat))
            Swing();

        if (isAuthority && fixedAge >= _duration)
            outer.SetNextStateToMain();
    }

    public override void OnExit()
    {
        if (_inHitPause)
            ExitHitPause();

        base.OnExit();
    }

    public override InterruptPriority GetMinimumInterruptPriority() => InterruptPriority.Skill;

    protected abstract void PlayStrikeAnimation();

    protected abstract void SpawnSwingEffects();

    protected OverlapAttack CreateAttack(float damagePercent, float procCoefficient) => new()
    {
        attacker = gameObject,
        inflictor = gameObject,
        teamIndex = GetTeam(),
        damage = Percent.Of(damageStat, damagePercent),
        procCoefficient = procCoefficient,
        hitEffectPrefab = HitEffect,
        forceVector = Vector3.zero,
        pushAwayForce = 1f,
        impactSound = MinerAssets.pickHitEventDef.index,
        hitBoxGroup = FindHitBoxGroup(HitBoxGroupName),
        isCrit = RollCrit(),
        damageType = DamageTypeCombo.GenericPrimary,
    };

    private void UpdateHitPause(float deltaTime)
    {
        fixedAge -= deltaTime;
        _hitPauseTimer -= deltaTime;

        if (_hitPauseTimer <= 0f)
            ExitHitPause();
        else
            HoldHitPause();
    }

    private void PlaySwingSound()
    {
        _hasPlayedSound = true;
        Util.PlayAttackSpeedSound(SwingSound, gameObject, attackSpeedStat);
    }

    private void Swing()
    {
        if (!_hasSwung)
            BeginSwing();

        if (isAuthority && _attack.Fire())
            OnHit();
    }

    private void BeginSwing()
    {
        _hasSwung = true;
        AddRecoil(-1f * RecoilAmplitude, -2f * RecoilAmplitude, -0.5f * RecoilAmplitude, 0.5f * RecoilAmplitude);
        SpawnSwingEffects();
    }

    private void OnHit()
    {
        if (!_hasConnected)
            OnFirstHit();

        if (!_inHitPause)
            EnterHitPause();
    }

    private void OnFirstHit()
    {
        _hasConnected = true;

        if (!characterMotor.isGrounded)
            SmallHop(characterMotor, AirHitHop / Mathf.Sqrt(attackSpeedStat));

        if (TryGetComponent<HeatController>(out var heat))
            heat.AddHeat(HeatPerHit);
    }

    private void EnterHitPause()
    {
        _hitStopCachedState = CreateHitStopCachedState(characterMotor, _animator, ExcavateAnimations.PlaybackRate);
        _hitPauseTimer = HitPauseScale * GroundLight.hitPauseDuration / attackSpeedStat;
        _inHitPause = true;
    }

    private void HoldHitPause()
    {
        characterMotor.velocity = Vector3.zero;
        _animator.SetFloat(ExcavateAnimations.PlaybackRate, 0f);
    }

    private void ExitHitPause()
    {
        ConsumeHitStopCachedState(_hitStopCachedState, characterMotor, _animator);
        _inHitPause = false;
    }
}
