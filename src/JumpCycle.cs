namespace GTFOBalance;

internal sealed class JumpCycle
{
    internal enum Phase { Other, Ground, Jump, Fall }
    private Phase last;
    internal int TotalJumps { get; set; } = 2;
    private int remaining;
    private bool queued, held;
    private float groundPress, earliest;
    private const float InputWindow = 0.15f;
    private const float MinimumSeparation = 0.10f;

    internal void Reset()
    {
        last = Phase.Other;
        remaining = 0;
        queued = held = false;
        groundPress = float.NegativeInfinity;
    }

    // Sample once per frame. A held key alone must never trigger the second jump.
    internal bool Advance(Phase phase, bool down, bool isHeld, float now, bool missedTakeoff = false)
    {
        bool pressed = down || (!held && isHeld);
        held = isHeld;
        var previous = last;
        last = phase;
        if (phase == Phase.Other)
        {
            Reset();
            held = isHeld;
            return false;
        }
        if (phase == Phase.Ground)
        {
            if (previous != Phase.Ground || now - groundPress > InputWindow)
            {
                groundPress = float.NegativeInfinity;
                queued = false;
            }
            if (pressed)
            {
                if (float.IsFinite(groundPress)) queued = true;
                else groundPress = now;
            }
            remaining = 0;
            return false;
        }

        if (previous == Phase.Ground && (phase == Phase.Jump || missedTakeoff))
        {
            remaining = TotalJumps - 1;
            // Accept a distinct second press even if GTFO just entered Jump this frame.
            bool sawFirst = now - groundPress <= InputWindow;
            queued = sawFirst && (queued || pressed);
            earliest = now + MinimumSeparation;
        }
        else if (remaining > 0 && pressed) queued = true;

        if (remaining <= 0 || !queued || (phase == Phase.Jump && now < earliest)) return false;
        remaining--;
        earliest = now + MinimumSeparation;
        queued = false;
        return true;
    }

    internal static float Speed(float initial, int percent) => initial * (percent / 100f);
}
