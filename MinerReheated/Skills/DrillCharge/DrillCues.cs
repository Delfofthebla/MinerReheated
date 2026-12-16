using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;
using MinerSounds = DiggerPlugin.Sounds;

namespace MinerReheated.Skills.DrillCharge;

internal static class DrillCues
{
    public static void Register() => NetworkingAPI.RegisterMessageType<DrillCueMessage>();

    public static void Rev(GameObject miner) => Play(miner, DrillCue.Rev, 0f);

    public static void Impact(GameObject miner, float weight) => Play(miner, DrillCue.Impact, weight);

    public static void Receive(GameObject miner, DrillCue cue, float weight, bool relayToClients)
    {
        if (relayToClients)
            Broadcast(miner, cue, weight);
        else if (miner && !Util.HasEffectiveAuthority(miner))
            PlayOn(miner, cue, weight);
    }

    private static void Play(GameObject miner, DrillCue cue, float weight)
    {
        PlayOn(miner, cue, weight);

        if (NetworkServer.active)
            Broadcast(miner, cue, weight);
        else
            new DrillCueMessage(miner, cue, weight, relayToClients: true).Send(NetworkDestination.Server);
    }

    private static void Broadcast(GameObject miner, DrillCue cue, float weight) => new DrillCueMessage(miner, cue, weight, relayToClients: false).Send(NetworkDestination.Clients);

    private static void PlayOn(GameObject miner, DrillCue cue, float weight)
    {
        if (cue == DrillCue.Rev)
            Util.PlaySound(MinerSounds.DrillCharge, miner);
        else if (miner.TryGetComponent<DrillMotion>(out var motion))
            motion.Impact(weight);
    }
}
