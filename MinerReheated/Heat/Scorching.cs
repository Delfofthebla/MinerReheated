using RoR2;

namespace MinerReheated.Heat;

internal static class Scorching
{
    // The authority's Heat changes first; the buff mirroring it only arrives after a round trip through the server.
    public static bool IsScorching(this CharacterBody body)
    {
        if (body.hasEffectiveAuthority && body.TryGetComponent<HeatController>(out var heat))
            return heat.IsScorching;

        return body.HasBuff(ScorchingBuff.Def);
    }

    public static bool IsScorching(this GenericSkill skillSlot) => skillSlot.characterBody && skillSlot.characterBody.IsScorching();
}
