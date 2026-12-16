using System.Reflection;
using EntityStates.Digger;
using MinerPlugin = DiggerPlugin.DiggerPlugin;

namespace MinerReheated.Patches;

internal static class MinerMethods
{
    private static readonly BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    public static MethodInfo Start { get; } = typeof(MinerPlugin).GetMethod(nameof(MinerPlugin.Start), PrivateInstance);
    public static MethodInfo UpdatePassiveBuff { get; } = typeof(DiggerMain).GetMethod(nameof(DiggerMain.UpdatePassiveBuff), PrivateInstance);
}
