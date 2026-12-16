using System.Linq;
using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Heat.Visuals;
using MinerReheated.Skills.DrillCharge;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Burnout;

public class BurnoutSkill : BaseSkillState
{
    private static readonly float OverlayAlpha = 15f;
    private static readonly float OverlayFadeDuration = 0.4f;
    private static readonly float PullStopDistance = 3f;
    private static readonly float FinalPushDistance = 10f;
    private static readonly float MinPullTime = 0.2f;
    private static readonly float LandingLead = 0.1f;

    private float _windup;
    private GameObject _inhale;
    private TemporaryOverlayInstance _overlay;
    private MovementLock _movementLock;

    public override void OnEnter()
    {
        base.OnEnter();
        var settings = MinerReheatedPlugin.Settings;
        _windup = Mathf.Max(settings.BurnoutWindup.Value / attackSpeedStat, MinPullTime + LandingLead);
        BurnoutAnimations.PlayWindup(this, _windup);
        StartInhale();
        _overlay = FireOverlay.FadeIn(GetModelTransform(), _windup, OverlayAlpha);

        if (!isAuthority)
            return;

        _movementLock = new MovementLock(characterMotor, characterBody, Percent.Of(1f, settings.BurnoutWindupMoveSpeed.Value));
        _movementLock.Engage();
        PullEnemies(settings.BurnoutPullRadius.Value, Percent.Of(FinalPushDistance, settings.BurnoutPullStrengthPercent.Value));
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!isAuthority)
            return;

        _movementLock.Hold();

        if (fixedAge >= _windup)
            outer.SetNextState(new BurnoutExplosion { activatorSkillSlot = activatorSkillSlot });
    }

    public override void OnExit()
    {
        if (_inhale)
            Destroy(_inhale);

        FadeOverlay();

        if (isAuthority)
            _movementLock.Release();

        base.OnExit();
    }

    public override InterruptPriority GetMinimumInterruptPriority() => InterruptPriority.Pain;

    private void StartInhale()
    {
        var model = GetModelTransform();

        if (model)
            _inhale = Object.Instantiate(ReheatedBundle.BurnoutInhale, model, false);
    }

    private void FadeOverlay()
    {
        if (_overlay != null)
            FireOverlay.Remove(_overlay);

        FireOverlay.FadeOut(GetModelTransform(), OverlayFadeDuration, OverlayAlpha);
    }

    private void PullEnemies(float radius, float pullDistance)
    {
        if (pullDistance <= 0f)
            return;

        var center = characterBody.footPosition;
        var enemies = new SphereSearch { origin = characterBody.corePosition, radius = radius, mask = LayerIndex.entityPrecise.mask }
            .RefreshCandidates()
            .FilterCandidatesByHurtBoxTeam(TeamMask.GetEnemyTeams(GetTeam()))
            .FilterCandidatesByDistinctHurtBoxEntities()
            .GetHurtBoxes()
            .Select(hurtBox => hurtBox.healthComponent)
            .Where(enemy => enemy.body);

        Carry.Send(enemies.Select(enemy => PullOrder(enemy, center, pullDistance)).ToList());
    }

    private CarryOrder PullOrder(HealthComponent enemy, Vector3 center, float pullDistance)
    {
        var foot = enemy.body.footPosition;
        var toMiner = CarryOrder.ShovePath(enemy.body, center - foot);
        var travel = Mathf.Clamp(toMiner.magnitude - PullStopDistance, 0f, pullDistance);

        return CarryOrder.Shove(enemy, foot + travel * toMiner.normalized, _windup - LandingLead);
    }
}
