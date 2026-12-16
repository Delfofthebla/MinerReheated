using System.Collections.Generic;
using MinerReheated.Assets;
using RoR2;
using UnityEngine;

namespace MinerReheated.Heat.Visuals;

internal static class ScorchingPalette
{
    private static readonly float RampIndex = 1f;
    private static readonly float NoRamp = 0f;
    private static readonly int MainTexture = Shader.PropertyToID("_MainTex");
    private static readonly int EliteRamp = Shader.PropertyToID("_EliteRamp");
    private static readonly int EmissionTexture = Shader.PropertyToID("_EmTex");
    private static readonly int EmissionPower = Shader.PropertyToID("_EmPower");
    private static readonly Color RedHot = new(1f, 0.45f, 0.15f);
    private static readonly MaterialPropertyBlock PropertyBlock = new();
    private static readonly HashSet<string> SharedLayoutPalettes = ["texMiner", "texMinerMolten", "texMinerPuple", "texMinerIron", "texMinerGold", "texMinerDiamond"];

    public static void Apply(CharacterModel model)
    {
        var look = ReheatedBundle.MinerScorching;
        var palette = look.GetTexture(MainTexture);
        var glowTexture = look.GetTexture(EmissionTexture);
        var glowColor = look.GetColor(CommonShaderProperties._EmColor);
        var glow = look.GetFloat(EmissionPower);

        foreach (var rendererInfo in model.baseRendererInfos)
        {
            if (UsesSharedLayout(rendererInfo))
            {
                SetBlock(rendererInfo.renderer, palette, null, NoRamp);
                SetEmission(rendererInfo, glowTexture, glowColor, glow);
            }
            else
            {
                SetBlock(rendererInfo.renderer, null, ReheatedBundle.ScorchingRamp, RampIndex);
                SetEmission(rendererInfo, MainTextureOf(rendererInfo), RedHot, glow);
            }
        }
    }

    public static void Restore(CharacterModel model)
    {
        var sharedRamp = Shader.GetGlobalTexture(EliteRamp);

        foreach (var rendererInfo in model.baseRendererInfos)
        {
            SetBlock(rendererInfo.renderer, MainTextureOf(rendererInfo), sharedRamp, model.shaderEliteRampIndex + 1);
            RestoreEmission(rendererInfo);
        }
    }

    private static bool UsesSharedLayout(CharacterModel.RendererInfo rendererInfo)
    {
        var texture = MainTextureOf(rendererInfo);

        return texture && SharedLayoutPalettes.Contains(texture.name);
    }

    private static Texture MainTextureOf(CharacterModel.RendererInfo rendererInfo)
    {
        var material = rendererInfo.defaultMaterial;

        return material && material.HasProperty(MainTexture)
            ? material.GetTexture(MainTexture)
            : null;
    }

    private static void SetBlock(Renderer renderer, Texture mainTexture, Texture eliteRamp, float eliteIndex)
    {
        if (!renderer)
            return;

        renderer.GetPropertyBlock(PropertyBlock);

        if (mainTexture)
            PropertyBlock.SetTexture(MainTexture, mainTexture);

        if (eliteRamp)
            PropertyBlock.SetTexture(EliteRamp, eliteRamp);

        PropertyBlock.SetFloat(CommonShaderProperties._EliteIndex, eliteIndex);
        renderer.SetPropertyBlock(PropertyBlock);
    }

    private static bool CanGlow(CharacterModel.RendererInfo rendererInfo)
    {
        var material = rendererInfo.defaultMaterial;

        return rendererInfo.renderer && material && material.HasProperty(EmissionTexture) && material.HasProperty(EmissionPower);
    }

    private static void SetEmission(CharacterModel.RendererInfo rendererInfo, Texture texture, Color color, float power)
    {
        if (!CanGlow(rendererInfo) || !texture)
            return;

        rendererInfo.renderer.GetPropertyBlock(PropertyBlock);
        PropertyBlock.SetTexture(EmissionTexture, texture);
        PropertyBlock.SetColor(CommonShaderProperties._EmColor, color);
        PropertyBlock.SetFloat(EmissionPower, power);
        rendererInfo.renderer.SetPropertyBlock(PropertyBlock);
    }

    private static void RestoreEmission(CharacterModel.RendererInfo rendererInfo)
    {
        if (!CanGlow(rendererInfo))
            return;

        var material = rendererInfo.defaultMaterial;
        var texture = material.GetTexture(EmissionTexture) ?? Texture2D.whiteTexture;

        SetEmission(rendererInfo, texture, material.GetColor(CommonShaderProperties._EmColor), material.GetFloat(EmissionPower));
    }
}
