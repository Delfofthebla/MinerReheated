using EntityStates;
using UnityEngine;

namespace MinerReheated.Assets;

internal static class MinerModel
{
    public static readonly string BodyStateMachine = "Body";
    public static readonly string WeaponStateMachine = "Weapon";
    public static readonly string FullBodyLayer = "FullBody, Override";
    public static readonly string GestureLayer = "Gesture, Override";
    public static readonly string PickLayer = "Pick, Override";
    public static readonly string EmptyState = "BufferEmpty";
    public static readonly string CrushHitBoxGroup = "Crush";
    public static readonly string CrushExplosionMuzzle = "CrushMuzzleExplosion";
    public static readonly string DrillParticles = "DrillChargeEffect";
    public static readonly string BodyRoot = "Pelvis";
    public static readonly string Chest = "Chest";
    public static readonly int DrillAngle = Animator.StringToHash("DrillCharge.offset");

    private static readonly float FlipDuration = 0.3f;

    public static ParticleSystem FindParticles(this ChildLocator childLocator, string childName) => childLocator.FindChild(childName).GetComponentInChildren<ParticleSystem>();

    public static void PlayDrillExit(BaseState state)
    {
        if (state.isGrounded)
            state.PlayAnimation(FullBodyLayer, EmptyState);
        else
            state.PlayAnimation(FullBodyLayer, "Flip", "Flip.playbackRate", FlipDuration);
    }
}
