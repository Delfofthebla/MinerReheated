using System;
using System.Collections;
using System.Reflection;
using MinerReheated.Survivor;
using MonoMod.RuntimeDetour;
using RoR2;
using UnityEngine;
using MinerPlugin = DiggerPlugin.DiggerPlugin;

namespace MinerReheated.Patches;

internal static class SharedSkinsPatch
{
    private static readonly MethodInfo InitSkinCatalog = typeof(SkinCatalog).GetMethod(nameof(SkinCatalog.Init), BindingFlags.Static | BindingFlags.NonPublic);
    private static Hook _initSkinCatalogHook;

    public static void Install() => _initSkinCatalogHook = new Hook(InitSkinCatalog, ShareMinerSkins);

    // Skin mods rebuild / resort the skinlist at unknown times. We have to reapply them to our variant afterwards.
    private static IEnumerator ShareMinerSkins(Func<IEnumerator> orig)
    {
        if (ReheatedMiner.BodyPrefab)
            SkinController(ReheatedMiner.BodyPrefab).skins = SkinController(MinerPlugin.characterBodyPrefab).skins;

        return orig();
    }

    private static ModelSkinController SkinController(GameObject body) => body.GetComponent<ModelLocator>().modelTransform.GetComponent<ModelSkinController>();
}
