namespace GTFOBalance;

internal sealed class JumpCycle
{
    internal enum Phase { Other, Ground, Jump, Fall }
    private Phase last;
    private bool available;

    internal void Reset()
    {
        last = Phase.Other;
        available = false;
    }

    internal bool Advance(Phase phase, bool pressed)
    {
        // Only a jump from the ground arms the second press. Ignore takeoff input.
        bool takeoff = last == Phase.Ground && phase == Phase.Jump;
        last = phase;
        if (phase is Phase.Other or Phase.Ground || takeoff)
        {
            available = takeoff;
            return false;
        }
        if (!available || !pressed) return false;
        available = false;
        return true;
    }

    internal static float Speed(float initial, int percent) => initial * (percent / 100f);
}
