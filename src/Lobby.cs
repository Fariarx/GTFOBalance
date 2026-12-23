using GTFO.API;
using SNetwork;
using UnityEngine;

namespace GTFOBalance;

internal static class Lobby
{
    internal static readonly SharedLobby Room = new();
    private const string Snapshot = Plugin.Id + ".4.snapshot";
    private const string Proposal = Plugin.Id + ".4.proposal";
    private static bool registered, hosting;
    private static ulong owner;
    private static float broadcastAt, retryAt;
    internal static bool Received { get; private set; }
    internal static bool Locked { get; private set; }
    internal static bool Client => owner != 0 && !hosting;
    internal static bool Active => !Locked && registered && owner != 0 &&
        GameStateManager.CurrentStateName == eGameStateName.Lobby &&
        SNet.Master != null && SNet.Master.Lookup == owner && SNet.IsMaster == hosting;

    internal static void Freeze()
    {
        if (Locked) return;
        var settings = owner != 0 && (hosting || Received) && BalanceData.Ready
            ? BalancePanel.Effective : null;
        MultiJump.Configure(settings);
        PackEffects.Configure(settings);
        FunEffects.Configure(settings);
        Locked = true;
        BalancePanel.Leave();
    }

    internal static void Unlock()
    {
        MultiJump.Configure(null);
        PackEffects.Configure(null);
        FunEffects.Configure(null);
        Locked = false;
        broadcastAt = 0;
    }

    internal static void Commit()
    {
        BalanceData.Apply();
        broadcastAt = 0;
    }

    internal static void SendEdit(byte[] patch)
    {
        if (!Active || hosting || !Received || !Room.Shared) return;
        try { NetworkAPI.InvokeFreeSizedEvent(Proposal, patch, SNet.Master); }
        catch (Exception e) { Plugin.Logger.LogWarning(e.Message); }
    }

    private static void OnProposal(ulong sender, byte[] request)
    {
        try
        {
            if (!Active || !hosting || !Room.Shared || !BalanceData.Ready || sender == owner) return;
            if (!SNet.TryGetPlayer(sender, out var participant) || participant == null || participant.IsBot) return;
            BalancePanel.Accept(request, true);
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    private static void OnSnapshot(ulong sender, byte[] packet)
    {
        try
        {
            if (!Active || hosting || sender != owner) return;
            var values = Protocol.Read(Room, packet, BalancePanel.min, BalancePanel.max);
            if (values == null) return;
            BalancePanel.Session = values;
            BalanceData.Apply();
            Received = BalanceData.Ready;
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    internal static void Tick()
    {
        if (Locked || Time.unscaledTime < retryAt) return;
        try
        {
            if (!registered)
            {
                if (!NetworkAPI.IsEventRegistered(Snapshot)) NetworkAPI.RegisterFreeSizedEvent(Snapshot, OnSnapshot);
                if (!NetworkAPI.IsEventRegistered(Proposal)) NetworkAPI.RegisterFreeSizedEvent(Proposal, OnProposal);
                registered = true;
            }
            var state = GameStateManager.CurrentStateName;
            if (state == eGameStateName.Generating || state == eGameStateName.InLevel) { Freeze(); return; }
            if (state is not (eGameStateName.Lobby or eGameStateName.NoLobby or eGameStateName.Offline or eGameStateName.FakeLobby)) return;
            var master = state == eGameStateName.Lobby ? SNet.Master : null;
            ulong id = master == null ? 0 : master.Lookup;
            bool host = id != 0 && SNet.IsMaster;
            if (id != owner || host != hosting)
            {
                BalancePanel.Leave();
                owner = id;
                hosting = host;
                Received = false;
                Room.Reset(host ? DateTime.UtcNow.Ticks : 0);
                BalancePanel.Reload();
                Commit();
                Plugin.Logger.LogInfo($"Lobby changed. Host={host}, active={Active}");
            }
            if (!host || !BalanceData.Ready || Time.unscaledTime < broadcastAt) return;
            broadcastAt = Time.unscaledTime + 2;
            NetworkAPI.InvokeFreeSizedEvent(Snapshot, Room.Encode(Protocol.Pack(BalancePanel.Effective)));
        }
        catch (Exception e)
        {
            retryAt = Time.unscaledTime + 3;
            Plugin.Logger.LogWarning("Lobby update: " + e);
        }
    }
}
