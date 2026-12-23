namespace GTFOBalance;

// One byte per slider, expressed in steps for that slider.
public static class Protocol
{
    public static byte[] Pack(int[] values)
    {
        if (values.Length != SharedLobby.N) throw new ArgumentException(nameof(values));
        return values.Select((n, i) => checked((byte)(n / SliderInfo.Step(i)))).ToArray();
    }

    public static int[]? Read(SharedLobby peer, byte[] packet, int[] min, int[] max)
    {
        if (packet.Length != SharedLobby.Header + SharedLobby.N) return null;
        var result = new int[SharedLobby.N];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = SliderInfo.Step(i) * packet[SharedLobby.Header + i];
            if (result[i] < min[i] || result[i] > max[i]) return null;
        }
        return peer.ReadHeader(packet) ? result : null;
    }

    // Human-readable check for matching lobby settings, not authentication.
    public static string Code(int[] values)
    {
        uint result = 17;
        foreach (int value in values) result = unchecked(result * 1009 + (uint)value);
        return (result & 0xFFFFFF).ToString("X6");
    }

    public static int Scale(int value, int percent) =>
        (int)Math.Round(value * (double)percent / 100, MidpointRounding.AwayFromZero);
}
