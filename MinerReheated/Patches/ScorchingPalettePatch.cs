using System;
using System.Reflection;
using MinerReheated.Heat;
using MinerReheated.Heat.Visuals;
using MonoMod.RuntimeDetour;
using RoR2;

namespace MinerReheated.Patches;

internal static class ScorchingPalettePatch
{
    private static readonly MethodInfo UpdateMaterials = typeof(CharacterModel).GetMethod(nameof(CharacterModel.UpdateMaterials), BindingFlags.Instance | BindingFlags.NonPublic);
    private static Hook _updateMaterialsHook;

    public static void Install() => _updateMaterialsHook = new Hook(UpdateMaterials, ApplyWhileScorching);

    // Apply our scorch overlay after everybody else. Overrides elite aspects and some other CharacterModel/R2API calls.
    private static void ApplyWhileScorching(Action<CharacterModel> orig, CharacterModel self)
    {
        orig(self);

        if (!self.body || !self.body.IsScorching())
            return;

        ScorchingPalette.Apply(self);
    }
}
