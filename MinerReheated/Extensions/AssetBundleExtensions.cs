using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MinerReheated;

internal static class AssetBundleExtensions
{
    private static readonly string StubPrefix = "Stubbed";

    public static IEnumerator UpgradeStubbedTexturesAsync(this AssetBundle bundle)
    {
        var request = bundle.LoadAllAssetsAsync<Material>();
        yield return request;
        yield return Addressables.InitializeAsync();

        foreach (var material in request.allAssets.OfType<Material>())
        {
            foreach (var property in material.GetTexturePropertyNames())
                yield return UpgradeStubbedTexture(material, property);
        }
    }

    private static IEnumerator UpgradeStubbedTexture(Material material, string property)
    {
        var stub = material.GetTexture(property);

        if (!stub || !stub.name.StartsWith(StubPrefix, StringComparison.Ordinal))
            yield break;

        var name = stub.name.Substring(StubPrefix.Length);
        var key = FindTextureKey(name);

        if (key == null)
        {
            MinerReheatedPlugin.Log.LogWarning($"{material.name}.{property}: the game has no texture named {name}");
            yield break;
        }

        var load = Addressables.LoadAssetAsync<Texture>(key);
        yield return load;

        material.SetTexture(property, load.Result);
    }

    private static string FindTextureKey(string name)
    {
        foreach (var locator in Addressables.ResourceLocators)
        {
            var key = locator.Keys.OfType<string>().FirstOrDefault(address => IsFileNamed(address, name) && locator.Locate(address, typeof(Texture), out _));

            if (key != null)
                return key;
        }

        return null;
    }

    private static bool IsFileNamed(string address, string name)
    {
        var fileName = address.Substring(address.LastIndexOf('/') + 1);

        return fileName.LastIndexOf('.') == name.Length && fileName.StartsWith(name, StringComparison.Ordinal);
    }
}
