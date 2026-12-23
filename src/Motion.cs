namespace GTFOBalance;

internal static class Motion
{
    internal static float Boost(int percent, float seconds) =>
        1f + percent / 100f * Math.Clamp(seconds / 3f, 0f, 1f);

    internal static float Glide(int ice, float dt) =>
        ice == 0 ? 0f : MathF.Exp(-dt / (.007f * ice));
}
