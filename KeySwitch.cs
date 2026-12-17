// KeySwitch - makes Right Alt + Shift toggle input language both ways (like Left Alt + Shift)
// tani: low-level keyboard hook: when RAlt is held and Shift is pressed, swallow the chord
// and synthesize a clean Left Alt + Shift so the native language switch toggles AR <-> EN.
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class Program
{
    const int WH_KEYBOARD_LL = 13;
    const int WM_KEYDOWN = 0x0100;
    const int WM_KEYUP = 0x0101;
    const int WM_SYSKEYDOWN = 0x0104;
    const int WM_SYSKEYUP = 0x0105;
    const uint KEYEVENTF_KEYUP = 0x0002;
    const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
    const uint INPUT_KEYBOARD = 1;
    const long MAGIC = 0x4B535701; // marks our own injected events

    [StructLayout(LayoutKind.Sequential)]
    struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Explicit, Size = 40)]
    struct INPUT
    {
        [FieldOffset(0)] public uint type;
        [FieldOffset(8)] public KEYBDINPUT ki;
    }

    delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")]
    static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr GetModuleHandle(string lpModuleName);
    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    static IntPtr hookId = IntPtr.Zero;
    static LowLevelKeyboardProc hookProc; // keep reference

    static bool raltHeld, lshiftHeld, rshiftHeld, suppress;
    static int toggleCount;

    static string LogPath
    {
        get
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KeySwitch");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "keyswitch.log");
        }
    }

    static void Log(string msg)
    {
        try
        {
            if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 200000) File.Delete(LogPath);
            File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + msg + "\r\n");
        }
        catch { }
    }

    static INPUT Key(ushort vk, ushort scan, uint flags)
    {
        INPUT i = new INPUT();
        i.type = INPUT_KEYBOARD;
        i.ki.wVk = vk;
        i.ki.wScan = scan;
        i.ki.dwFlags = flags;
        i.ki.time = 0;
        i.ki.dwExtraInfo = new IntPtr(MAGIC);
        return i;
    }

    static void TriggerToggle()
    {
        // Release any AltGr state first (RAlt + fake LCtrl were let through), then send a clean LAlt+LShift
        INPUT[] a = new INPUT[6];
        a[0] = Key(0xA5, 0x38, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP); // RAlt up
        a[1] = Key(0xA2, 0x1D, KEYEVENTF_KEYUP);                          // LCtrl up
        a[2] = Key(0xA4, 0x38, 0);                                        // LAlt down
        a[3] = Key(0xA0, 0x2A, 0);                                        // LShift down
        a[4] = Key(0xA0, 0x2A, KEYEVENTF_KEYUP);                          // LShift up
        a[5] = Key(0xA4, 0x38, KEYEVENTF_KEYUP);                          // LAlt up
        uint sent = SendInput((uint)a.Length, a, Marshal.SizeOf(typeof(INPUT)));
        toggleCount++;
        Log("Toggle #" + toggleCount + " triggered (SendInput sent=" + sent + ")");
    }

    static IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            KBDLLHOOKSTRUCT k = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));

            // Always let our own synthetic toggle events through untouched
            if (k.dwExtraInfo.ToInt64() == MAGIC)
                return CallNextHookEx(hookId, nCode, wParam, lParam);

            int msg = wParam.ToInt32();
            bool isDown = (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN);
            bool isUp = (msg == WM_KEYUP || msg == WM_SYSKEYUP);
            if (!isDown && !isUp)
                return CallNextHookEx(hookId, nCode, wParam, lParam);

            uint vk = k.vkCode;
            uint scan = k.scanCode;

            bool isRAlt = (vk == 0xA5) || (vk == 0x11 && scan == 0x38 && (k.flags & 0x01) != 0);
            bool isLCtrl = (vk == 0xA2) || (vk == 0x11 && scan == 0x1D);
            bool isLShift = (vk == 0xA0) || (vk == 0x10 && scan == 0x2A);
            bool isRShift = (vk == 0xA1) || (vk == 0x10 && scan == 0x36);
            bool isShift = isLShift || isRShift;

            if (isRAlt)
            {
                if (isDown)
                {
                    raltHeld = true;
                    suppress = false;
                }
                else
                {
                    raltHeld = false;
                    if (suppress)
                    {
                        if (!lshiftHeld && !rshiftHeld) suppress = false;
                        return (IntPtr)1;
                    }
                }
                return CallNextHookEx(hookId, nCode, wParam, lParam);
            }

            if (isShift)
            {
                if (isDown)
                {
                    bool fresh = isLShift ? !lshiftHeld : !rshiftHeld;
                    if (isLShift) lshiftHeld = true; else rshiftHeld = true;
                    if (fresh && raltHeld && !suppress)
                    {
                        suppress = true;
                        TriggerToggle();
                        return (IntPtr)1;
                    }
                    if (suppress) return (IntPtr)1;
                }
                else
                {
                    if (isLShift) lshiftHeld = false; else rshiftHeld = false;
                    if (suppress)
                    {
                        if (!raltHeld && !lshiftHeld && !rshiftHeld) suppress = false;
                        return (IntPtr)1;
                    }
                }
                return CallNextHookEx(hookId, nCode, wParam, lParam);
            }

            if (suppress && isLCtrl)
                return (IntPtr)1;

            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }
        return CallNextHookEx(hookId, nCode, wParam, lParam);
    }

    [STAThread]
    static void Main()
    {
        bool createdNew;
        using (Mutex m = new Mutex(true, "Local\\KeySwitch_SingleInstance", out createdNew))
        {
            if (!createdNew) return;
            Log("=== KeySwitch started ===");
            hookProc = HookProc;
            using (Process cur = Process.GetCurrentProcess())
            using (ProcessModule mod = cur.MainModule)
            {
                hookId = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, GetModuleHandle(mod.ModuleName), 0);
            }
            if (hookId == IntPtr.Zero)
            {
                Log("SetWindowsHookEx FAILED err=" + Marshal.GetLastWin32Error());
                return;
            }
            Log("Hook installed OK");
            Application.Run();
            UnhookWindowsHookEx(hookId);
        }
    }
}
