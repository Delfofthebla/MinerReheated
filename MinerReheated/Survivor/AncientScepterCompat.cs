using System.Runtime.CompilerServices;
using AncientScepter;
using RoR2.Skills;

namespace MinerReheated.Survivor;

internal static class AncientScepterCompat
{
    // Keeps AncientScepter.dll unloaded when Ancient Scepter isn't installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void AddScepterSkill(SkillDef scepterSkill, string bodyName, SkillDef replacedSkill)
        => AncientScepterItem.instance.RegisterScepterSkill(scepterSkill, bodyName, replacedSkill);
}
