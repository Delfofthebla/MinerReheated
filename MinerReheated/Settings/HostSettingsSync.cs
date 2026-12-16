using System;
using System.Collections.Generic;
using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using RoR2.Networking;
using UnityEngine;
using UnityEngine.Networking;

namespace MinerReheated.Settings;

internal static class HostSettingsSync
{
    private static readonly float SendDelayAfterChange = 0.5f;

    private static Action _applySettings;
    private static float? _sendAt;

    private static MinerSettings Settings => MinerReheatedPlugin.Settings;

    public static void Install(Action applySettings)
    {
        _applySettings = applySettings;

        NetworkingAPI.RegisterMessageType<HostSettingsMessage>();

        NetworkUser.onPostNetworkUserStart += _ => SendToClients();
        Run.onRunStartGlobal += _ => SendToClients();
        Settings.Changed += ScheduleSend;
        RoR2Application.onUpdate += SendWhenSettled;
        NetworkManagerSystem.onStopClientGlobal += RevertToLocalValues;
    }

    public static void ReceiveHostValues(IReadOnlyDictionary<int, string> hostValues)
    {
        if (NetworkServer.active)
            return;

        var missingFromHost = Settings.UseHostValues(hostValues);
        if (missingFromHost.Count > 0)
            MinerReheatedPlugin.Log.LogWarning($"The host's build of the mod doesn't have these settings, so they use their defaults: {string.Join(", ", missingFromHost)}");

        _applySettings();
    }

    private static void ScheduleSend() => _sendAt = Time.unscaledTime + SendDelayAfterChange;

    private static void SendWhenSettled()
    {
        if (_sendAt == null || Time.unscaledTime < _sendAt)
            return;

        _sendAt = null;
        SendToClients();
    }

    private static void SendToClients()
    {
        if (!NetworkServer.active)
            return;

        new HostSettingsMessage(Settings.SerializeLocalValues()).Send(NetworkDestination.Clients);
    }

    private static void RevertToLocalValues()
    {
        Settings.UseLocalValues();
        _applySettings();
    }
}
