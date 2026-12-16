using MinerReheated.Assets;
using R2API;
using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.ToTheStars;

internal class StarFlame : MonoBehaviour
{
    private static readonly float PrefabRadius = 7f;
    private static readonly float PrefabHeight = 7f;

    private EffectComponent _effect;

    public static void Register()
    {
        ReheatedBundle.StarFlame.AddComponent<StarFlame>();
        ContentAddition.AddEffect(ReheatedBundle.StarFlame);
    }

    public static void Spawn(Vector3 position, float radius, float height)
    {
        var effectData = new EffectData { origin = position, scale = radius / PrefabRadius, genericFloat = height / PrefabHeight };
        EffectManager.SpawnEffect(ReheatedBundle.StarFlame, effectData, true);
    }

    private void Awake()
    {
        _effect = GetComponent<EffectComponent>();
        _effect.OnEffectComponentReset += StretchToHeight;
    }

    private void StretchToHeight(bool hasEffectData)
    {
        if (!hasEffectData)
            return;

        var scale = transform.localScale;
        transform.localScale = new Vector3(scale.x, _effect.effectData.genericFloat, scale.z);
    }
}
