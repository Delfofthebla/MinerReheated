using System.Collections.Generic;
using R2API.Networking.Interfaces;
using UnityEngine.Networking;

namespace MinerReheated.Settings;

internal sealed class HostSettingsMessage(Dictionary<int, string> hostValues) : INetMessage
{
    private Dictionary<int, string> _hostValues = hostValues;

    public HostSettingsMessage() : this([])
    {
    }

    public void Serialize(NetworkWriter writer)
    {
        writer.Write(_hostValues.Count);

        foreach (var (key, value) in _hostValues)
        {
            writer.Write(key);
            writer.Write(value);
        }
    }

    public void Deserialize(NetworkReader reader)
    {
        var count = reader.ReadInt32();
        _hostValues = new Dictionary<int, string>(count);

        for (var i = 0; i < count; i++)
            _hostValues[reader.ReadInt32()] = reader.ReadString();
    }

    public void OnReceived() => HostSettingsSync.ReceiveHostValues(_hostValues);
}
