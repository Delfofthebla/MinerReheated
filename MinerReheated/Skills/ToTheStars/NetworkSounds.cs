using R2API;
using RoR2;
using UnityEngine;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.ToTheStars;

internal static class NetworkSounds
{
    public static NetworkSoundEventDef StarShot { get; private set; }

    public static void Register() => StarShot = Create("MinerReheatedStarShot", MinerSounds.ToTheStars);

    private static NetworkSoundEventDef Create(string name, string eventName)
    {
        var sound = ScriptableObject.CreateInstance<NetworkSoundEventDef>();
        sound.name = name;
        sound.eventName = eventName;

        ContentAddition.AddNetworkSoundEventDef(sound);
        return sound;
    }
}
