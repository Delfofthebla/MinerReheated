using RoR2;
using UnityEngine.Networking;

namespace MinerReheated.Skills.Shared;

internal static class Invincibility
{
    public static void Grant(CharacterBody body)
    {
        if (NetworkServer.active)
            body.AddBuff(RoR2Content.Buffs.HiddenInvincibility);
    }

    public static void Revoke(CharacterBody body, float lingerDuration = 0f)
    {
        if (!NetworkServer.active)
            return;

        body.RemoveBuff(RoR2Content.Buffs.HiddenInvincibility);

        if (lingerDuration > 0f)
            body.AddTimedBuff(RoR2Content.Buffs.HiddenInvincibility, lingerDuration);
    }
}
