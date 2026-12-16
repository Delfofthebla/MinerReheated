using R2API;
using RoR2;
using UnityEngine;

namespace MinerReheated;

internal static class CustomBuff
{
    public static BuffDef Register(string name, bool canStack, Sprite icon = null)
    {
        var buff = ScriptableObject.CreateInstance<BuffDef>();
        buff.name = name;
        buff.canStack = canStack;
        buff.iconSprite = icon;
        buff.isHidden = !icon;

        ContentAddition.AddBuffDef(buff);
        return buff;
    }
}
