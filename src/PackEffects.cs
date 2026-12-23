namespace GTFOBalance;

// One pack may pass through multiple receivers. Scale each resource only once per use.
internal static class PackEffects
{
    internal const int Health = 25, Ammo = 26, Tool = 27, Disinfection = 28;
    private static int[]? settings;
    [ThreadStatic] private static int depth;
    [ThreadStatic] private static int applied;

    internal static void Configure(int[]? values)
    {
        settings = values == null ? null : (int[])values.Clone();
        depth = applied = 0;
    }

    internal static void Begin()
    {
        if (depth++ == 0) applied = 0;
    }

    internal static void End()
    {
        if (depth > 0) depth--;
    }

    private static float Factor(int index)
    {
        var values = settings;
        if (depth == 0 || values == null) return 1f;
        int bit = 1 << (index - Health);
        if ((applied & bit) != 0) return 1f;
        applied |= bit;
        return values[index] / 100f;
    }

    internal static void Scale(int index, ref float amount)
    {
        if (amount > 0) amount *= Factor(index);
    }

    internal static void Refill(ref float standard, ref float special, ref float tool)
    {
        if (standard > 0 || special > 0)
        {
            float factor = Factor(Ammo);
            if (standard > 0) standard *= factor;
            if (special > 0) special *= factor;
        }
        Scale(Tool, ref tool);
    }
}
