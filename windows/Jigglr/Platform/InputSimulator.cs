using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Jigglr.Core;

namespace Jigglr.Platform
{
    /// <summary>Echte invoer via SendInput: telt mee als activiteit voor Windows, Teams, Slack en dergelijke. Geen beheerdersrechten nodig.</summary>
    internal static class InputSimulator
    {
        private static readonly int InputSize = Marshal.SizeOf(typeof(Native.INPUT));

        public static PointD CursorPosition
        {
            get
            {
                Native.GetCursorPos(out var p);
                return new PointD(p.X, p.Y);
            }
        }

        public static RectD VirtualDesktop
        {
            get
            {
                int x = Native.GetSystemMetrics(Native.SM_XVIRTUALSCREEN);
                int y = Native.GetSystemMetrics(Native.SM_YVIRTUALSCREEN);
                int w = Native.GetSystemMetrics(Native.SM_CXVIRTUALSCREEN);
                int h = Native.GetSystemMetrics(Native.SM_CYVIRTUALSCREEN);
                return new RectD(x, y, x + w, y + h);
            }
        }

        /// <summary>Seconden sinds de laatste toets of muisbeweging (van wie dan ook).</summary>
        public static double UserIdleSeconds
        {
            get
            {
                var info = new Native.LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(Native.LASTINPUTINFO)) };
                if (!Native.GetLastInputInfo(ref info)) return 0;
                uint ms = unchecked(Native.GetTickCount() - info.dwTime);
                return ms / 1000.0;
            }
        }

        public static void MoveTo(PointD p)
        {
            var vd = VirtualDesktop;
            double w = Math.Max(1, vd.Right - vd.Left - 1), h = Math.Max(1, vd.Bottom - vd.Top - 1);
            int nx = (int)Math.Round((p.X - vd.Left) * 65535.0 / w);
            int ny = (int)Math.Round((p.Y - vd.Top) * 65535.0 / h);
            Send(Mouse(nx, ny, 0, Native.MOUSEEVENTF_MOVE | Native.MOUSEEVENTF_ABSOLUTE | Native.MOUSEEVENTF_VIRTUALDESK));
        }

        public static void Click()
        {
            Send(Mouse(0, 0, 0, Native.MOUSEEVENTF_LEFTDOWN), Mouse(0, 0, 0, Native.MOUSEEVENTF_LEFTUP));
        }

        /// <summary>Scrolt één klein stapje (positief = omhoog/rechts).</summary>
        public static void Scroll(int dx, int dy)
        {
            if (dy != 0) Send(Mouse(0, 0, unchecked((uint)(dy * 15)), Native.MOUSEEVENTF_WHEEL));
            if (dx != 0) Send(Mouse(0, 0, unchecked((uint)(dx * 15)), Native.MOUSEEVENTF_HWHEEL));
        }

        /// <summary>Drukt F15 in: bestaat op vrijwel geen toetsenbord en doet in apps niets, maar telt wel als activiteit.</summary>
        public static void SilentKeyPress()
        {
            Send(Key(Native.VK_F15, 0), Key(Native.VK_F15, Native.KEYEVENTF_KEYUP));
        }

        private static Native.INPUT Mouse(int dx, int dy, uint data, uint flags) => new Native.INPUT
        {
            type = Native.INPUT_MOUSE,
            U = new Native.InputUnion { mi = new Native.MOUSEINPUT { dx = dx, dy = dy, mouseData = data, dwFlags = flags } },
        };

        private static Native.INPUT Key(ushort vk, uint flags) => new Native.INPUT
        {
            type = Native.INPUT_KEYBOARD,
            U = new Native.InputUnion { ki = new Native.KEYBDINPUT { wVk = vk, dwFlags = flags } },
        };

        private static void Send(params Native.INPUT[] inputs)
        {
            try { Native.SendInput((uint)inputs.Length, inputs, InputSize); }
            catch (Exception e) { Debug.WriteLine(e); }
        }

        /// <summary>Procesnaam (zonder .exe) van het venster op de voorgrond.</summary>
        public static string ForegroundProcessName()
        {
            try
            {
                var hwnd = Native.GetForegroundWindow();
                if (hwnd == IntPtr.Zero) return null;
                Native.GetWindowThreadProcessId(hwnd, out var pid);
                using var p = Process.GetProcessById((int)pid);
                return p.ProcessName;
            }
            catch { return null; }
        }
    }
}
