using R2API.Networking.Interfaces;
using UnityEngine;
using UnityEngine.Networking;

namespace MinerReheated.Skills.DrillCharge;

internal sealed class DrillCueMessage(GameObject miner, DrillCue cue, float weight, bool relayToClients) : INetMessage
{
    private GameObject _miner = miner;
    private DrillCue _cue = cue;
    private float _weight = weight;
    private bool _relayToClients = relayToClients;

    public DrillCueMessage() : this(null, default, 0f, false)
    {
    }

    public void Serialize(NetworkWriter writer)
    {
        writer.Write(_miner);
        writer.Write((byte)_cue);
        writer.Write(_weight);
        writer.Write(_relayToClients);
    }

    public void Deserialize(NetworkReader reader)
    {
        _miner = reader.ReadGameObject();
        _cue = (DrillCue)reader.ReadByte();
        _weight = reader.ReadSingle();
        _relayToClients = reader.ReadBoolean();
    }

    public void OnReceived() => DrillCues.Receive(_miner, _cue, _weight, _relayToClients);
}
