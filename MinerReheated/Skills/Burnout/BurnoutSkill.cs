using System.Linq;
using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Heat.Visuals;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Burnout;

public class BurnoutSkill : BaseSkillState
{
    private static readonly float OverlayAlpha = 15f;
    private static readonly float OverlayFadeDuration = 0.4f;
    private static readonly float PullStopDistance = 3f;
    private static readonly float Windup = 0.45f;
    private static readonly float WindupMoveSpeedShare = 0.3f;
    private static readonly float PullRadius = 18f;
    private static readonly float PullDistance = 6f;
    private static readonly float MinPullTime = 0.2f;
    private static readonly float LandingLead = 0.1f;

    private float _windup;
    private GameObject _inhale;
    private TemporaryOverlayInstance _overlay;
    private MovementLock _movementLock;

    public override void OnEnter()
    {
        base.OnEnter();
        _windup = Mathf.Max(Windup / attackSpeedStat, MinPullTime + LandingLead);
        BurnoutAnimations.PlayWindup(this, _windup);
        StartInhale();
        _overlay = FireOverlay.FadeIn(GetModelTransform(), _windup, OverlayAlpha);

        if (!isAuthority)
            return;

        _movementLock = new MovementLock(characterMotor, characterBody, WindupMoveSpeedShare);
        _movementLock.Engage();
        PullEnemies();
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

    private void PullEnemies()
    {
        var center = characterBody.footPosition;
        var enemies = new SphereSearch { origin = characterBody.corePosition, radius = PullRadius, mask = LayerIndex.entityPrecise.mask }
            .RefreshCandidates()
            .FilterCandidatesByHurtBoxTeam(TeamMask.GetEnemyTeams(GetTeam()))
            .FilterCandidatesByDistinctHurtBoxEntities()
            .GetHurtBoxes()
            .Select(hurtBox => hurtBox.healthComponent)
            .Where(enemy => enemy.body && BodySize.IsMovable(enemy.body));

        Carry.Send(enemies.Select(enemy => PullOrder(enemy, center)));
    }

    private CarryOrder PullOrder(HealthComponent enemy, Vector3 center)
    {
        var body = enemy.body;
        var foot = body.footPosition;
        var toMiner = body.ShovePath(center - foot);
        var travel = BodySize.SpeedShare(body) * Mathf.Clamp(toMiner.magnitude - PullStopDistance, 0f, PullDistance);

        return CarryOrder.Toward(enemy, foot + travel * toMiner.normalized, _windup - LandingLead);
    }
}
