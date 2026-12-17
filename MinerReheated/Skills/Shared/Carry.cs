using System.Collections.Generic;
using System.Linq;
using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;

namespace MinerReheated.Skills.Shared;

internal static class Carry
{
    private static readonly PhysForceFlags LaunchFlags = PhysForceFlags.ignoreGroundStick | PhysForceFlags.resetVelocity | PhysForceFlags.massIsOne;

    public static void Register()
    {
        NetworkingAPI.RegisterMessageType<CarryMessage>();
        GlobalEventManager.onServerDamageDealt += CarriedBody.ReleaseToNewCarry;
    }

    public static void Send(IEnumerable<CarryOrder> orders)
    {
        var list = orders.ToList();
        if (list.Count == 0)
            return;

        new CarryMessage(list).Send(NetworkDestination.Server);
    }

    public static void ApplyServer(IReadOnlyList<CarryOrder> orders)
    {
        foreach (var order in orders)
        {
            if (order.Target && order.Target.alive)
                Apply(order);
        }
    }

    private static void Apply(CarryOrder order)
    {
        var force = PhysForceInfo.Create(LaunchFlags);
        force.force = order.Velocity;
        order.Target.TakeDamageForce(force);

        CarriedBody.Hold(order);
    }
}
