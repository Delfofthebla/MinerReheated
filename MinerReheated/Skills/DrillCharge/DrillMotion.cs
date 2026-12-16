using MinerReheated.Assets;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.DrillCharge;

public class DrillMotion : MonoBehaviour
{
    private static readonly float DegreesPerTurn = 360f;
    private static readonly float SpinTurnsPerSecond = 4f;
    private static readonly float ImpactSpinFade = 0.25f;
    private static readonly float FullKickDistance = 0.3f;
    private static readonly float KickRecovery = 0.12f;
    private static readonly float LightestKickShare = 0.5f;

    private ModelLocator _modelLocator;
    private Transform _bodyBone;
    private Vector3 _axis;
    private bool _drilling;
    private float _spinAngle;
    private float _impactSpinTimeLeft;
    private float _kickTimeLeft;
    private float _kickDistance;

    private float ImpactFade => _impactSpinTimeLeft / ImpactSpinFade;

    private float KickOffset => _kickDistance * Mathf.Pow(_kickTimeLeft / KickRecovery, 2f);

    public void Begin() => _drilling = true;

    public void Aim(Vector3 drillDirection) => _axis = drillDirection;

    public void End()
    {
        _drilling = false;
        _spinAngle = 0f;
        _impactSpinTimeLeft = 0f;
        _kickTimeLeft = 0f;
    }

    public void Impact(float weight)
    {
        if (!_drilling)
            return;

        _impactSpinTimeLeft = ImpactSpinFade;
        _kickTimeLeft = KickRecovery;
        _kickDistance = Mathf.Lerp(LightestKickShare, 1f, weight) * FullKickDistance;
    }

    private void Awake() => _modelLocator = GetComponent<ModelLocator>();

    private void LateUpdate()
    {
        if (!_drilling || !FindBodyBone())
            return;

        var deltaTime = Time.deltaTime;
        var turnsPerSecond = SpinTurnsPerSecond * (1f + ImpactFade);

        _spinAngle = (_spinAngle + DegreesPerTurn * turnsPerSecond * deltaTime) % DegreesPerTurn;
        PoseBodyBone();

        _impactSpinTimeLeft = Mathf.Max(0f, _impactSpinTimeLeft - deltaTime);
        _kickTimeLeft = Mathf.Max(0f, _kickTimeLeft - deltaTime);
    }

    private bool FindBodyBone()
    {
        if (!_bodyBone && _modelLocator && _modelLocator.modelChildLocator)
            _bodyBone = _modelLocator.modelChildLocator.FindChild(MinerModel.BodyRoot);

        return _bodyBone;
    }

    private void PoseBodyBone()
    {
        var parent = _bodyBone.parent;

        _bodyBone.localRotation = Quaternion.AngleAxis(_spinAngle, parent.InverseTransformDirection(_axis)) * _bodyBone.localRotation;
        _bodyBone.localPosition -= parent.InverseTransformVector(KickOffset * _axis);
    }
}
