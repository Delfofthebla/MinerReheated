using MinerReheated.Assets;
using RoR2;

namespace MinerReheated.Heat;

internal static class ScorchingBuff
{
    public static BuffDef Def { get; private set; }

    public static void Register() => Def = CustomBuff.Register("MinerReheatedScorching", canStack: false, ReheatedBundle.ScorchingIcon);
}
