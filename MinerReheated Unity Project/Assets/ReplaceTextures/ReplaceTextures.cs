using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

// Modeled after the ReplaceTextures community resource. Idk how well this will work for anyone else using my repo
// but I couldn't think of another way to be able to see game textures in unity without packaging them in my bundle.
// this likely has gaps/issues so i wouldn't trust it if you try and use it in your own project(s) with any texture.
public class ReplaceTextures : MonoBehaviour
{
#if UNITY_EDITOR
    private static readonly string Prefix = "Stubbed";

    private readonly Dictionary<string, Texture> _gameTextures = new Dictionary<string, Texture>();

    private void Awake()
    {
        Addressables.InitializeAsync().WaitForCompletion();

        foreach (var renderer in FindObjectsOfType<Renderer>(true))
            ReplaceStubbedTextures(renderer);
    }

    private void ReplaceStubbedTextures(Renderer renderer)
    {
        var materials = renderer.sharedMaterials;

        for (var index = 0; index < materials.Length; index++)
        {
            if (!materials[index])
                continue;

            var textures = GameTextureOverrides(materials[index]);

            if (!textures.isEmpty)
                renderer.SetPropertyBlock(textures, index);
        }
    }

    private MaterialPropertyBlock GameTextureOverrides(Material material)
    {
        var textures = new MaterialPropertyBlock();

        foreach (var property in material.GetTexturePropertyNames())
        {
            var gameTexture = GameTextureFor(material.GetTexture(property));

            if (gameTexture)
                textures.SetTexture(property, gameTexture);
        }

        return textures;
    }

    private Texture GameTextureFor(Texture texture)
    {
        if (!texture || !texture.name.StartsWith(Prefix, StringComparison.Ordinal))
            return null;

        var name = texture.name.Substring(Prefix.Length);

        if (!_gameTextures.TryGetValue(name, out var gameTexture))
            _gameTextures[name] = gameTexture = LoadGameTexture(name);

        return gameTexture;
    }

    private static Texture LoadGameTexture(string name)
    {
        var key = FindTextureKey(name);

        if (key == null)
        {
            Debug.LogWarning($"ReplaceTextures: the game has no texture named {name}");
            return null;
        }

        return Addressables.LoadAssetAsync<Texture>(key).WaitForCompletion();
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
#endif
}
