using MinerReheated.Assets;
using RoR2;
using UnityEngine;

namespace MinerReheated.Heat.Visuals;

internal static class FireOverlay
{
    private static readonly float MinDuration = 0.01f;

    public static TemporaryOverlayInstance Hold(Transform modelTransform, float alpha)
        => Animate(modelTransform, AnimationCurve.Constant(0f, 1f, alpha), 1f, removeAtEnd: false);

    public static TemporaryOverlayInstance FadeIn(Transform modelTransform, float duration, float alpha)
        => Animate(modelTransform, AnimationCurve.Linear(0f, 0f, 1f, alpha), duration, removeAtEnd: false);

    public static void FadeOut(Transform modelTransform, float duration, float alpha)
        => Animate(modelTransform, AnimationCurve.EaseInOut(0f, alpha, 1f, 0f), duration, removeAtEnd: true);

    public static TemporaryOverlayInstance Add(Transform modelTransform, Material material)
    {
        if (!modelTransform)
            return null;

        var characterModel = modelTransform.GetComponent<CharacterModel>();
        if (!characterModel)
            return null;

        var overlay = TemporaryOverlayManager.AddOverlay(characterModel.gameObject);
        overlay.originalMaterial = material;
        overlay.AddToCharacterModel(characterModel);

        return overlay;
    }

    public static void Remove(TemporaryOverlayInstance overlay) => TemporaryOverlayManager.RemoveOverlay(overlay.managerIndex);

    private static TemporaryOverlayInstance Animate(Transform modelTransform, AnimationCurve alphaCurve, float duration, bool removeAtEnd)
    {
        var overlay = Add(modelTransform, GameAssets.OnFire);
        if (overlay == null)
            return null;

        overlay.animateShaderAlpha = true;
        overlay.alphaCurve = alphaCurve;
        overlay.duration = Mathf.Max(duration, MinDuration);
        overlay.destroyComponentOnEnd = removeAtEnd;

        return overlay;
    }
}
