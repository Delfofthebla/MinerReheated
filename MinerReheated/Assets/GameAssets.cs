using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MinerReheated.Assets;

internal static class GameAssets
{
    public static GameObject OmniExplosion { get; private set; }
    public static GameObject LemurianBiteTrail { get; private set; }
    public static GameObject EmberTracer { get; private set; }
    public static GameObject LoaderMuzzleflash { get; private set; }
    public static GameObject FireMuzzleflash { get; private set; }
    public static GameObject IgniteExplosion { get; private set; }
    public static Material OnFire { get; private set; }

    public static void Load()
    {
        Load<GameObject>("RoR2/Base/Common/VFX/OmniExplosionVFX.prefab", asset => OmniExplosion = asset);
        Load<GameObject>("RoR2/Base/Lemurian/LemurianBiteTrail.prefab", asset => LemurianBiteTrail = asset);
        Load<GameObject>("RoR2/Base/Wisp/TracerEmbers.prefab", asset => EmberTracer = asset);
        Load<GameObject>("RoR2/Base/Loader/MuzzleflashLoader.prefab", asset => LoaderMuzzleflash = asset);
        Load<GameObject>("RoR2/Base/Lemurian/MuzzleflashFire.prefab", asset => FireMuzzleflash = asset);
        Load<GameObject>("RoR2/Base/IgniteOnKill/IgniteExplosionVFX.prefab", asset => IgniteExplosion = asset);
        Load<Material>("RoR2/Base/Common/matOnFire.mat", asset => OnFire = asset);
    }

    private static void Load<T>(string key, Action<T> store) => Addressables.LoadAssetAsync<T>(key).Completed += handle => store(handle.Result);
}
