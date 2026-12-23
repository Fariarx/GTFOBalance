using Agents;
using HarmonyLib;
using Player;
using SNetwork;
using UnityEngine;

namespace GTFOBalance;

[HarmonyPatch]
internal static class FunEffects
{
    private static int vamp, rocket, ice;
    private static float sprintStart, lastRun;
    private static IntPtr runner;

    internal static void Configure(int[]? settings)
    {
        vamp = settings?[SliderInfo.Vampirism] ?? 0;
        rocket = settings?[SliderInfo.Rocket] ?? 0;
        ice = settings?[SliderInfo.Ice] ?? 0;
        runner = IntPtr.Zero;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Dam_EnemyDamageBase), nameof(Dam_EnemyDamageBase.ProcessReceivedDamage))]
    private static void BeforeDamage(Dam_EnemyDamageBase __instance, out bool __state)
    {
        __state = vamp > 0 && SNet.IsMaster && __instance.Owner != null && __instance.Owner.Alive;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Dam_EnemyDamageBase), nameof(Dam_EnemyDamageBase.ProcessReceivedDamage))]
    private static void AfterDamage(Dam_EnemyDamageBase __instance, Agent damageSource, bool __state)
    {
        if (!__state || damageSource == null || __instance.Owner == null || __instance.Owner.Alive) return;
        var killer = damageSource.TryCast<PlayerAgent>();
        if (killer != null && killer.Alive && killer.Owner != null && !killer.Owner.IsBot)
            killer.GiveHealth(killer, vamp / 100f);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PLOC_Base), nameof(PLOC_Base.UpdateHorizontalVelocityOnGround))]
    private static void BeforeMove(PLOC_Base __instance, ref float moveSpeed, out Vector3 __state)
    {
        __state = default;
        if (rocket == 0 && ice == 0) return;
        var player = __instance.m_owner;
        if (player == null || !player.IsLocallyOwned || player.Owner.IsBot) return;
        var movement = player.Locomotion;
        if (ice > 0) __state = movement.HorizontalVelocity;
        if (rocket == 0) return;
        if (movement.m_currentStateEnum != PlayerLocomotion.PLOC_State.Run)
        {
            runner = IntPtr.Zero;
            return;
        }
        float now = Time.time;
        if (runner != player.Pointer || now - lastRun > Time.deltaTime + .05f) sprintStart = now;
        runner = player.Pointer;
        lastRun = now;
        moveSpeed *= Motion.Boost(rocket, now - sprintStart);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(PLOC_Base), nameof(PLOC_Base.UpdateHorizontalVelocityOnGround))]
    private static void AfterMove(PLOC_Base __instance, Vector3 __state)
    {
        if (ice == 0) return;
        var player = __instance.m_owner;
        if (player == null || !player.IsLocallyOwned || player.Owner.IsBot) return;
        var movement = player.Locomotion;
        movement.HorizontalVelocity = Vector3.Lerp(movement.HorizontalVelocity, __state, Motion.Glide(ice, Time.deltaTime));
    }
}
