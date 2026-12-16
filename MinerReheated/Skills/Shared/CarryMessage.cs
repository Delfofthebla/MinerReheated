using System.Collections.Generic;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine.Networking;

namespace MinerReheated.Skills.Shared;

internal sealed class CarryMessage(IReadOnlyList<CarryOrder> orders) : INetMessage
{
    private IReadOnlyList<CarryOrder> _orders = orders;

    public CarryMessage() : this([])
    {
    }

    public void Serialize(NetworkWriter writer)
    {
        writer.Write(_orders.Count);

        foreach (var order in _orders)
        {
            writer.Write(order.Target ? order.Target.gameObject : null);
            writer.Write(order.Velocity);
            writer.Write(order.Duration);
            writer.Write(order.ExitSpeedShare);
        }
    }

    public void Deserialize(NetworkReader reader)
    {
        var orders = new CarryOrder[reader.ReadInt32()];

        for (var i = 0; i < orders.Length; i++)
        {
            var target = reader.ReadGameObject();
            var health = target
                ? target.GetComponent<HealthComponent>()
                : null;

            orders[i] = new CarryOrder(health, reader.ReadVector3(), reader.ReadSingle(), reader.ReadSingle());
        }

        _orders = orders;
    }

    public void OnReceived() => Carry.ApplyServer(_orders);
}
