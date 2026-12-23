using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using GTFO.API;

namespace GTFOBalance;

[BepInPlugin(Id, "GTFO Balance", "1.3.0")]
[BepInProcess("GTFO.exe")]
[BepInDependency("dev.gtfomodding.gtfo-api")]
public sealed class Plugin : BasePlugin
{
    public const string Id = "Fariarx.GTFOBalance";
    internal static ManualLogSource Logger = null!;
    public override void Load()
    {
        Logger = Log;
        BalancePanel.Bind(Config);
        BalancePanel.Reload();
        var harmony = new Harmony(Id);
        harmony.CreateClassProcessor(typeof(MenuChatGuard)).Patch();
        harmony.CreateClassProcessor(typeof(MenuInputGuard)).Patch();
        harmony.CreateClassProcessor(typeof(PackPatches)).Patch();
        harmony.CreateClassProcessor(typeof(FunEffects)).Patch();
        harmony.CreateClassProcessor(typeof(BalanceData)).Patch();
        LevelAPI.OnBuildStart += Lobby.Freeze;
        LevelAPI.OnLevelCleanup += Lobby.Unlock;
        ClassInjector.RegisterTypeInIl2Cpp<PanelDriver>();
        AddComponent<PanelDriver>();
        Log.LogInfo("GTFO Balance loaded. F6 opens the balance menu.");
    }
}

public sealed class PanelDriver : MonoBehaviour
{
    public PanelDriver(IntPtr ptr) : base(ptr) { }
    private void Update()
    {
        Lobby.Tick();
        try { BalancePanel.Update(); }
        catch (Exception ex) { BalancePanel.CloseError(ex); }
    }

    private void LateUpdate()
    {
        try { MultiJump.Tick(); }
        catch (Exception ex)
        {
            MultiJump.Configure(null);
            Plugin.Logger.LogError("Multi-jump disabled for this expedition: " + ex);
        }
    }

    private void OnGUI()
    {
        try { BalancePanel.Draw(); }
        catch (Exception ex) { BalancePanel.CloseError(ex); }
    }
}
