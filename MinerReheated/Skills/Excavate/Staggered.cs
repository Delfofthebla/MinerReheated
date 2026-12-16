using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace MinerReheated.Skills.Excavate;

public class Staggered : BaseState, SetStateOnHurt.ICustomState
{
    private static readonly string FlinchLayer = "Flinch";
    private static readonly int FlinchStart = Animator.StringToHash("FlinchStart");
    private static readonly int EmptyState = Animator.StringToHash("BufferEmpty");
    private static readonly float CrossfadeDuration = 0.1f;

    private Animator _animator;
    private float _animatorSpeed;
    private GameObject _stunEffect;

    public float Duration { get; private set; }
    public InterruptPriority Priority { get; private set; }

    public void SetCustomInfo(SetStateOnHurt.CustomStateInfo info)
    {
        Duration = info.duration;
        Priority = (InterruptPriority)info.genericUInt;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        StopMoving();
        FreezeAnimator();

        if (StunState.stunVfxPrefab)
            _stunEffect = Object.Instantiate(StunState.stunVfxPrefab, transform);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (isAuthority && fixedAge >= Duration)
            outer.SetNextStateToMain();
    }

    public override void OnExit()
    {
        if (_stunEffect)
            Destroy(_stunEffect);

        if (_animator)
            Recoil();

        base.OnExit();
    }

    public override InterruptPriority GetMinimumInterruptPriority() => Priority;

    public override void OnSerialize(NetworkWriter writer)
    {
        base.OnSerialize(writer);
        writer.Write(Duration);
        writer.Write((int)Priority);
    }

    public override void OnDeserialize(NetworkReader reader)
    {
        base.OnDeserialize(reader);
        Duration = reader.ReadSingle();
        Priority = (InterruptPriority)reader.ReadInt32();
    }

    private void StopMoving()
    {
        if (characterBody)
            characterBody.isSprinting = false;

        if (characterMotor)
            characterMotor.moveDirection = Vector3.zero;

        if (characterDirection)
            characterDirection.moveVector = characterDirection.forward;

        if (rigidbodyMotor)
            rigidbodyMotor.moveVector = Vector3.zero;
    }

    private void FreezeAnimator()
    {
        _animator = GetModelAnimator();
        if (!_animator)
            return;

        _animatorSpeed = _animator.speed;
        _animator.speed = 0f;
    }

    private void Recoil()
    {
        _animator.speed = _animatorSpeed;
        EmptyOverrideLayers(_animator);
        PlayFlinch(_animator);
    }

    private static void EmptyOverrideLayers(Animator animator)
    {
        for (var layer = 0; layer < animator.layerCount; layer++)
        {
            if (animator.HasState(layer, EmptyState))
                animator.CrossFadeInFixedTime(EmptyState, CrossfadeDuration, layer);
        }
    }

    private static void PlayFlinch(Animator animator)
    {
        var layer = animator.GetLayerIndex(FlinchLayer);

        if (layer >= 0)
            animator.Play(FlinchStart, layer);
    }
}
