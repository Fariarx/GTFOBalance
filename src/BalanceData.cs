using GameData;
using HarmonyLib;

namespace GTFOBalance;

// Store the starting value in every setter. Repeated changes always use the same baseline.
[HarmonyPatch(typeof(GameDataInit), nameof(GameDataInit.Initialize))]
internal static class BalanceData
{
    private static readonly List<Action<int[]>> rules = new();
    private static IntPtr playerPointer;
    private static int[]? applied;
    internal static bool Ready => applied != null && !BalancePanel.Failure;
    internal static string Code { get; private set; } = "------";

    static void Multiply(int index, float baseline, Action<float> write) =>
        rules.Add(v => write(baseline * (v[index] / 100f)));

    static void Quantity(int index, int baseline, Action<int> write) =>
        rules.Add(v => write(Protocol.Scale(baseline, v[index])));

    [HarmonyPostfix]
    private static void Capture()
    {
        try
        {
            var p = GameDataBlockBase<PlayerDataBlock>.GetBlock(1);
            if (p == null) throw new InvalidOperationException("Player block unavailable");
            if (p.Pointer == playerPointer && rules.Count > 0 && applied != null)
            {
                Apply(true);
                return;
            }
            playerPointer = p.Pointer;
            rules.Clear();
            applied = null;
            Multiply(0, p.health, x => p.health = x);
            Quantity(2, p.AmmoStandardInitial, x => p.AmmoStandardInitial = x);
            Quantity(2, p.AmmoStandardInitialOnDropin, x => p.AmmoStandardInitialOnDropin = x);
            Quantity(2, p.AmmoStandardMaxCap, x => p.AmmoStandardMaxCap = x);
            Quantity(2, p.AmmoSpecialInitial, x => p.AmmoSpecialInitial = x);
            Quantity(2, p.AmmoSpecialInitialOnDropin, x => p.AmmoSpecialInitialOnDropin = x);
            Quantity(2, p.AmmoSpecialMaxCap, x => p.AmmoSpecialMaxCap = x);
            rules.Add(v => p.healthRegenRelMax = v[3] / 100f);
            Multiply(4, p.friendlyFireMulti, x => p.friendlyFireMulti = x);
            Multiply(14, p.healthRegenPerSecond, x => p.healthRegenPerSecond = x);
            Multiply(15, p.fallDamageMin, x => p.fallDamageMin = x);
            Multiply(15, p.fallDamageMax, x => p.fallDamageMax = x);
            Multiply(16, p.walkMoveSpeed, x => p.walkMoveSpeed = x);
            Multiply(17, p.runMoveSpeed, x => p.runMoveSpeed = x);
            Multiply(18, p.crouchMoveSpeed, x => p.crouchMoveSpeed = x);
            Multiply(19, p.ladderMoveSpeed, x => p.ladderMoveSpeed = x);
            Multiply(20, p.jumpVelInitial, x => p.jumpVelInitial = x);
            float jumpLimit = p.jumpVerticalVelocityMax;
            rules.Add(v => p.jumpVerticalVelocityMax = jumpLimit * Math.Max(1f, v[20] / 100f) *
                (v[SliderInfo.JumpCount] > 1 ? Math.Max(1f, v[SliderInfo.JumpStrength] / 100f) : 1f));
            Multiply(SliderInfo.Gravity, p.jumpGravityMulDefault, x => p.jumpGravityMulDefault = x);
            Multiply(SliderInfo.Gravity, p.jumpGravityMulButtonReleased, x => p.jumpGravityMulButtonReleased = x);
            Multiply(SliderInfo.Gravity, p.jumpGravityMulAfterPeak, x => p.jumpGravityMulAfterPeak = x);
            Multiply(SliderInfo.Gravity, p.jumpGravityMulFalling, x => p.jumpGravityMulFalling = x);
            Multiply(21, p.noAirTimeToEmpty, x => p.noAirTimeToEmpty = x);
            Multiply(22, p.noAirDamageRel, x => p.noAirDamageRel = x);

            foreach (var gun in GameDataBlockBase<ArchetypeDataBlock>.GetAllBlocks())
            {
                if (gun == null || gun.name.StartsWith("GEAR_SentryGun", StringComparison.Ordinal)) continue;
                if (gun.DefaultClipSize > 0)
                    Quantity(SliderInfo.Magazine, gun.DefaultClipSize, x => gun.DefaultClipSize = x);
                Multiply(1, gun.Damage, x => gun.Damage = x);
            }
            foreach (var zone in GameDataBlockBase<ExpeditionBalanceDataBlock>.GetAllBlocks())
            {
                if (zone == null) continue;
                Multiply(5, zone.EnemyPopulationPerZone, x => zone.EnemyPopulationPerZone = x);
                Quantity(6, zone.EnemyPatrolGroupsPerZone, x => zone.EnemyPatrolGroupsPerZone = x);
                Multiply(7, zone.HealthPerZone, x => zone.HealthPerZone = x);
                Multiply(8, zone.WeaponAmmoPerZone, x => zone.WeaponAmmoPerZone = x);
                Multiply(9, zone.ToolAmmoPerZone, x => zone.ToolAmmoPerZone = x);
                Multiply(10, zone.DisinfectionPerZone, x => zone.DisinfectionPerZone = x);
                Multiply(12, zone.WeakDoor4x4Health, x => zone.WeakDoor4x4Health = x);
                Multiply(12, zone.WeakDoor8x4Health, x => zone.WeakDoor8x4Health = x);
                Multiply(13, zone.GlueVolumeToDoorHealthConversion, x => zone.GlueVolumeToDoorHealthConversion = x);
            }
            foreach (var pool in GameDataBlockBase<ConsumableDistributionDataBlock>.GetAllBlocks())
                if (pool != null) Quantity(11, pool.SpawnsPerZone, x => pool.SpawnsPerZone = x);

            BalancePanel.Failure = false;
            Apply(true);
            Plugin.Logger.LogInfo($"Captured {rules.Count} game fields. Health {p.health}, ammo {p.AmmoStandardInitial}, regen cap {p.healthRegenRelMax}.");
        }
        catch (Exception ex)
        {
            rules.Clear();
            BalancePanel.Failure = true;
            Plugin.Logger.LogError(ex);
        }
    }

    internal static void Apply(bool force = false)
    {
        var next = BalancePanel.Effective;
        if (Lobby.Locked || rules.Count == 0 || (!force && applied != null && next.SequenceEqual(applied))) return;
        try
        {
            foreach (var rule in rules) rule(next);
            applied = next.ToArray();
            Code = Protocol.Code(next);
            BalancePanel.Failure = false;
            Plugin.Logger.LogInfo($"Applied balance {Code}");
        }
        catch (Exception ex)
        {
            BalancePanel.Failure = true;
            Code = "------";
            Plugin.Logger.LogError(ex);
        }
    }
}
