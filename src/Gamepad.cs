using System.Runtime.InteropServices;

namespace GTFOBalance;

internal static class Gamepad
{
    internal const int Up = 1, Down = 2, Left = 4, Right = 8, Toggle = 48,
        Previous = 256, Next = 512, Accept = 4096, Back = 8192;

    [StructLayout(LayoutKind.Sequential)]
    struct State
    {
        public uint Packet;
        public ushort Buttons;
        public byte LeftTrigger, RightTrigger;
        public short X, Y, RX, RY;
    }

    [DllImport("xinput1_4.dll")]
    static extern uint XInputGetState(uint index, out State state);

    static bool enabled = OperatingSystem.IsWindows();
    static float retry;
    static int held;

    internal static int Poll(float now, bool focused)
    {
        if (!enabled || now < retry) return 0;
        try
        {
            for (uint i = 0; i < 4; i++)
            {
                if (XInputGetState(i, out var state) != 0) continue;
                int next = Decode(state.Buttons, state.X, state.Y);
                int pressed = next & ~held;
                held = next;
                return focused ? pressed : 0;
            }
        }
        catch (DllNotFoundException) { enabled = false; }
        catch (EntryPointNotFoundException) { enabled = false; }
        held = 0;
        retry = now + 1;
        return 0;
    }

    internal static int Decode(int buttons, int x, int y)
    {
        int result = buttons & ~Toggle;
        if ((buttons & Toggle) == Toggle) result |= Toggle;
        if ((buttons & 15) == 0 && Math.Max(Math.Abs(x), Math.Abs(y)) > 16000)
            result |= Math.Abs(x) > Math.Abs(y) ? (x < 0 ? Left : Right) : (y < 0 ? Down : Up);
        return result;
    }
}
