using System.Collections.Generic;
using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.ToTheStars;

internal sealed class StarShots(BulletAttack bulletAttack, int tracerMuzzleIndex, bool scorching)
{
    private static readonly float BulletRadius = 1f;
    private static readonly float BlastForce = 2000f;

    private readonly TeamIndex _team = TeamComponent.GetObjectTeam(bulletAttack.owner);
    private readonly float _minEruptionDistance = MinerReheatedPlugin.Settings.ToTheStarsMinEruptionDistance.Value;
    private readonly HashSet<HealthComponent> _inColumn = [];
    private float _stopDistance;

    public void Fire(float facingYaw, float spread, int shotCount, StarBlast blast)
    {
        var center = bulletAttack.origin;
        var ringCount = shotCount - 1;

        bulletAttack.aimVector = Vector3.down;
        bulletAttack.radius = BulletRadius;
        bulletAttack.smartCollision = true;
        bulletAttack.hitCallback = TravelUntilStopped;

        FireFrom(center, blast);

        for (var i = 0; i < ringCount; i++)
            FireFrom(center + spread * AimAngles.Direction(facingYaw + i * 360f / ringCount, 0f), blast);
    }

    private void FireFrom(Vector3 origin, StarBlast blast)
    {
        _stopDistance = float.PositiveInfinity;
        bulletAttack.origin = origin;
        bulletAttack.Fire();

        var stopped = _stopDistance < bulletAttack.maxDistance;
        var end = origin + Mathf.Min(_stopDistance, bulletAttack.maxDistance) * Vector3.down;
        SpawnTracer(origin, end);

        if (stopped)
            Erupt(end, blast);
    }

    private bool TravelUntilStopped(BulletAttack attack, ref BulletAttack.BulletHit hitInfo)
    {
        if (hitInfo.distance >= _stopDistance)
            return false;

        var hurtBox = hitInfo.hitHurtBox;
        if (!hurtBox || !hurtBox.healthComponent)
        {
            _stopDistance = hitInfo.distance;
            return false;
        }

        if (FriendlyFireManager.ShouldDirectHitProceed(hurtBox.healthComponent, _team))
            _stopDistance = Mathf.Min(_stopDistance, Mathf.Max(hitInfo.distance, _minEruptionDistance));

        return true;
    }

    private void SpawnTracer(Vector3 origin, Vector3 end)
    {
        var effectData = new EffectData { origin = end, start = origin };
        effectData.SetChildLocatorTransformReference(bulletAttack.weapon, tracerMuzzleIndex);
        EffectManager.SpawnEffect(GameAssets.EmberTracer, effectData, true);
    }

    private void Erupt(Vector3 bottom, StarBlast blast)
    {
        var settings = MinerReheatedPlugin.Settings;
        var columnRadius = ScorchingScale(settings.ToTheStarsScorchingWidthPercent.Value) * blast.Radius;
        var columnHeight = ScorchingScale(settings.ToTheStarsScorchingHeightPercent.Value) * settings.ToTheStarsBlastHeight.Value;
        var halfHeight = columnHeight / 2f;
        var center = bottom + halfHeight * Vector3.up;

        StarFlame.Spawn(bottom, columnRadius, columnHeight);
        CollectColumnTargets(center, columnRadius, halfHeight);

        new BlastAttack
        {
            attacker = bulletAttack.owner,
            inflictor = bulletAttack.owner,
            teamIndex = _team,
            attackerFiltering = AttackerFiltering.CustomFilter,
            filterCallback = target => _inColumn.Contains(target.healthComponent),
            position = center,
            radius = new Vector2(columnRadius, halfHeight).magnitude,
            baseDamage = blast.Damage,
            crit = bulletAttack.isCrit,
            procCoefficient = bulletAttack.procCoefficient,
            damageColorIndex = bulletAttack.damageColorIndex,
            falloffModel = BlastAttack.FalloffModel.None,
            damageType = bulletAttack.damageType,
            bonusForce = BlastForce * Vector3.down,
        }.Fire();
    }

    private float ScorchingScale(float bonusPercent) => scorching
        ? 1f + Percent.Of(1f, bonusPercent)
        : 1f;

    private void CollectColumnTargets(Vector3 center, float columnRadius, float halfHeight)
    {
        _inColumn.Clear();

        foreach (var collider in Physics.OverlapBox(center, new Vector3(columnRadius, halfHeight, columnRadius), Quaternion.identity, LayerIndex.entityPrecise.mask))
        {
            if (!collider.TryGetComponent<HurtBox>(out var hurtBox) || !hurtBox.healthComponent)
                continue;

            var axisPoint = new Vector3(center.x, Mathf.Clamp(collider.bounds.center.y, center.y - halfHeight, center.y + halfHeight), center.z);
            var offset = collider.ClosestPoint(axisPoint) - axisPoint;
            offset.y = 0f;

            if (offset.sqrMagnitude <= columnRadius * columnRadius)
                _inColumn.Add(hurtBox.healthComponent);
        }
    }
}
