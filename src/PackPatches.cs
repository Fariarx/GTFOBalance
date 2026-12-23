using Gear;
using HarmonyLib;
using Player;

namespace GTFOBalance;

[HarmonyPatch]
internal static class PackPatches
{
    // Restrict changes to the synchronous use of an actual resource pack.
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ResourcePackFirstPerson), nameof(ResourcePackFirstPerson.ApplyPack))]
    private static void Begin() => PackEffects.Begin();

    [HarmonyPrefix]
    [HarmonyPatch(typeof(ResourcePackFirstPerson), nameof(ResourcePackFirstPerson.ApplyPackBot))]
    private static void BeginBot() => PackEffects.Begin();

    [HarmonyFinalizer]
    [HarmonyPatch(typeof(ResourcePackFirstPerson), nameof(ResourcePackFirstPerson.ApplyPack))]
    private static void End() => PackEffects.End();

    [HarmonyFinalizer]
    [HarmonyPatch(typeof(ResourcePackFirstPerson), nameof(ResourcePackFirstPerson.ApplyPackBot))]
    private static void EndBot() => PackEffects.End();

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayerAgent), nameof(PlayerAgent.GiveHealth))]
    private static void Heal(ref float amountRel) => PackEffects.Scale(PackEffects.Health, ref amountRel);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayerAgent), nameof(PlayerAgent.GiveDisinfection))]
    private static void Cleanse(ref float amountRel) => PackEffects.Scale(PackEffects.Disinfection, ref amountRel);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayerAgent), nameof(PlayerAgent.GiveAmmoRel))]
    private static void RefillPlayer(ref float ammoStandardRel, ref float ammoSpecialRel, ref float ammoClassRel)
        => PackEffects.Refill(ref ammoStandardRel, ref ammoSpecialRel, ref ammoClassRel);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(SentryGunInstance), nameof(SentryGunInstance.GiveAmmoRel))]
    private static void Refill(ref float ammoStandardRel, ref float ammoSpecialRel, ref float ammoClassRel)
        => PackEffects.Refill(ref ammoStandardRel, ref ammoSpecialRel, ref ammoClassRel);
}
