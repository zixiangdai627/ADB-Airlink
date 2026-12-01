using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public class Ui4
{
    public delegate bool E(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr p, E cb, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(E cb, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindowEnabled(IntPtr h);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int L, T, R, B; }

    public static string Text(IntPtr h) { StringBuilder s = new StringBuilder(600); GetWindowText(h, s, 600); return s.ToString(); }
    public static string Class(IntPtr h) { StringBuilder s = new StringBuilder(200); GetClassName(h, s, 200); return s.ToString(); }

    public static IntPtr FindWindow(string t)
    {
        IntPtr r = IntPtr.Zero;
        EnumWindows(delegate(IntPtr h, IntPtr z) { if (r == IntPtr.Zero && Text(h) == t && IsWindowVisible(h)) r = h; return true; }, IntPtr.Zero);
        return r;
    }

    public static IntPtr FindWindowContains(string t)
    {
        IntPtr r = IntPtr.Zero;
        EnumWindows(delegate(IntPtr h, IntPtr z) { if (r == IntPtr.Zero && Text(h).Contains(t) && IsWindowVisible(h)) r = h; return true; }, IntPtr.Zero);
        return r;
    }

    public static List<IntPtr> Kids(IntPtr p)
    {
        List<IntPtr> l = new List<IntPtr>();
        EnumChildWindows(p, delegate(IntPtr h, IntPtr z) { l.Add(h); return true; }, IntPtr.Zero);
        return l;
    }

    public static IntPtr FindText(IntPtr p, string t)
    {
        foreach (IntPtr h in Kids(p)) if (Text(h) == t) return h;
        return IntPtr.Zero;
    }

    public static IntPtr FindTextStarts(IntPtr p, string prefix)
    {
        foreach (IntPtr h in Kids(p)) if (Text(h).StartsWith(prefix, StringComparison.Ordinal)) return h;
        return IntPtr.Zero;
    }

    public static IntPtr FindTextContains(IntPtr p, string part)
    {
        foreach (IntPtr h in Kids(p)) if (Text(h).Contains(part)) return h;
        return IntPtr.Zero;
    }

    public static IntPtr ListView(IntPtr p)
    {
        foreach (IntPtr h in Kids(p)) if (Class(h).IndexOf("SysListView32", StringComparison.OrdinalIgnoreCase) >= 0) return h;
        return IntPtr.Zero;
    }

    public static int ItemCount(IntPtr lv) { return (int)SendMessage(lv, 0x1004, IntPtr.Zero, IntPtr.Zero); }

    public static void ClickClient(IntPtr h, int x, int y)
    {
        IntPtr lp = (IntPtr)((y << 16) | (x & 0xFFFF));
        PostMessage(h, 0x0200, IntPtr.Zero, lp);
        PostMessage(h, 0x0201, (IntPtr)1, lp);
        PostMessage(h, 0x0202, IntPtr.Zero, lp);
    }

    public static void ClickClientSync(IntPtr h, int x, int y)
    {
        IntPtr lp = (IntPtr)((y << 16) | (x & 0xFFFF));
        SendMessage(h, 0x0200, IntPtr.Zero, lp);
        SendMessage(h, 0x0201, (IntPtr)1, lp);
        SendMessage(h, 0x0202, IntPtr.Zero, lp);
    }

    public static void ClickScreen(int sx, int sy)
    {
        SetCursorPos(sx, sy);
        mouse_event(0x0002, 0, 0, 0, IntPtr.Zero);
        mouse_event(0x0004, 0, 0, 0, IntPtr.Zero);
    }

    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint f, int dx, int dy, uint d, IntPtr e);

    public static void Enter(IntPtr h)
    {
        PostMessage(h, 0x0100, (IntPtr)13, IntPtr.Zero);
        PostMessage(h, 0x0101, (IntPtr)13, IntPtr.Zero);
    }

    public static string Enabled(IntPtr p, string label)
    {
        IntPtr h = FindText(p, label);
        if (h == IntPtr.Zero) return "missing";
        return IsWindowEnabled(h) ? "on" : "off";
    }

    public static string All(IntPtr p)
    {
        StringBuilder sb = new StringBuilder();
        foreach (IntPtr h in Kids(p))
        {
            string t = Text(h);
            if (t.Length > 0) sb.Append("[" + t + "]");
        }
        return sb.ToString();
    }
}