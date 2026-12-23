namespace GTFOBalance;

// The host owns the revision of each slider. Changing permissions invalidates queued edits.
public sealed class SharedLobby
{
    public const int N = 29;
    public const int Header = 9 + N * 8;
    public long Revision { get; private set; }
    public bool Shared { get; private set; }
    public long[] Stamps { get; } = new long[N];

    public void Reset(long seed)
    {
        Shared = false;
        Revision = seed;
        Array.Fill(Stamps, seed);
    }

    public void Switch()
    {
        Shared = !Shared;
        Array.Fill(Stamps, ++Revision);
    }

    public byte[] Encode(byte[] payload)
    {
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        w.Write(Revision);
        w.Write(Shared);
        foreach (var n in Stamps) w.Write(n);
        w.Write(payload);
        return stream.ToArray();
    }

    public bool ReadHeader(byte[] packet)
    {
        if (packet.Length <= Header || packet[8] > 1) return false;
        long next = BitConverter.ToInt64(packet, 0);
        if (next < Revision || next <= 0) return false;
        var stamps = new long[N];
        for (int i = 0; i < N; i++)
        {
            long v = BitConverter.ToInt64(packet, 9 + 8 * i);
            if (v < Stamps[i] || v > next) return false;
            stamps[i] = v;
        }
        stamps.CopyTo(Stamps, 0);
        Revision = next;
        Shared = packet[8] == 1;
        return true;
    }

    public byte[] Edit(int[] values, bool[] changed)
    {
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        for (int i = 0; i < N; i++)
        {
            if (!changed[i]) continue;
            w.Write((byte)i);
            w.Write(Stamps[i]);
            w.Write((short)values[i]);
        }
        return stream.ToArray();
    }

    public bool Merge(byte[] patch, int[] current, int[] min, int[] max, bool remote)
    {
        if ((remote && !Shared) || patch.Length == 0 || patch.Length % 11 != 0 || patch.Length > 11 * N) return false;
        var seen = new bool[N];
        var changes = new Dictionary<int, int>();
        for (int j = 0; j < patch.Length; j += 11)
        {
            int i = patch[j];
            if (i >= N || seen[i]) return false;
            seen[i] = true;
            long stamp = BitConverter.ToInt64(patch, j + 1);
            int n = BitConverter.ToInt16(patch, j + 9);
            if (!SliderInfo.ValidToggle(i, n) || n < min[i] || n > max[i] || n % 5 != 0) return false;
            if (stamp == Stamps[i] && n != current[i]) changes.Add(i, n);
        }
        if (changes.Count == 0) return false;
        Revision++;
        foreach (var pair in changes) { current[pair.Key] = pair.Value; Stamps[pair.Key] = Revision; }
        return true;
    }
}
