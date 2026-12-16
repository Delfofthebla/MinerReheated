using System;
using EntityStates.Digger;
using MinerReheated.Survivor;
using MonoMod.RuntimeDetour;

namespace MinerReheated.Patches;

internal static class GoldRushRemovalPatch
{
    private static Hook _passiveBuffHook;

    public static void Install() => _passiveBuffHook = new Hook(MinerMethods.UpdatePassiveBuff, SkipAdrenalineWithHeat);

    // This is needed because we copy the MinerBody and gold rush is baked into it.
    private static void SkipAdrenalineWithHeat(Action<DiggerMain> orig, DiggerMain self)
    {
        if (self.characterBody.bodyIndex != ReheatedMiner.BodyIndex)
            orig(self);
    }
}
