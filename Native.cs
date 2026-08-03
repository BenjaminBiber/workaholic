using System.Runtime.InteropServices;

namespace Workaholic;

/// <summary>
/// Win32-Interop für Maus- und Tastatureingaben.
/// Es wird <c>SendInput</c> für echte Eingabe-Events verwendet (setzt den Windows-Idle-Timer
/// zurück), und <c>SetCursorPos</c> nur zum exakten Wiederherstellen der Cursor-Position.
/// </summary>
internal static class Native
{
    // --- Konstanten -----------------------------------------------------------------------
    private const uint INPUT_MOUSE      = 0;
    private const uint INPUT_KEYBOARD   = 1;
    private const uint MOUSEEVENTF_MOVE = 0x0001; // relative Mausbewegung
    private const uint KEYEVENTF_KEYUP  = 0x0002; // Taste loslassen
    private const ushort VK_SHIFT       = 0x10;   // Umschalttaste

    // --- Öffentliche Helfer ---------------------------------------------------------------

    /// <summary>Bewegt die Maus relativ um (dx, dy) über ein echtes Eingabe-Event.</summary>
    public static void MoveMouseRelative(int dx, int dy)
    {
        var inputs = new[]
        {
            new INPUT
            {
                type = INPUT_MOUSE,
                u = new InputUnion
                {
                    mi = new MOUSEINPUT { dx = dx, dy = dy, dwFlags = MOUSEEVENTF_MOVE }
                }
            }
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    /// <summary>Drückt die Shift-Taste und lässt sie wieder los.</summary>
    public static void TapShift()
    {
        var inputs = new[]
        {
            new INPUT
            {
                type = INPUT_KEYBOARD,
                u = new InputUnion { ki = new KEYBDINPUT { wVk = VK_SHIFT } }
            },
            new INPUT
            {
                type = INPUT_KEYBOARD,
                u = new InputUnion { ki = new KEYBDINPUT { wVk = VK_SHIFT, dwFlags = KEYEVENTF_KEYUP } }
            }
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    // --- P/Invoke -------------------------------------------------------------------------

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetCursorPos(out Point lpPoint);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetCursorPos(int x, int y);

    // --- Structs --------------------------------------------------------------------------

    [StructLayout(LayoutKind.Sequential)]
    public struct Point
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion u;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
        [FieldOffset(0)] public HARDWAREINPUT hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HARDWAREINPUT
    {
        public uint uMsg;
        public ushort wParamL;
        public ushort wParamH;
    }
}
