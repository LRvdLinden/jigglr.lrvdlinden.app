using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Jigglr.Platform
{
    /// <summary>Globale sneltoets via RegisterHotKey (geen keyboard-hook, geen rechten nodig).</summary>
    internal sealed class HotKey : NativeWindow, IDisposable
    {
        private const int Id = 0x4A47; // "JG"
        private bool registered;
        public event Action Pressed;

        public HotKey() { CreateHandle(new CreateParams()); }

        /// <summary>Registreert de combinatie. Geeft false als een andere app hem al gebruikt.</summary>
        public bool Register(bool enabled, int modifiers, int key)
        {
            Unregister();
            if (!enabled || key == 0) return true;
            registered = Native.RegisterHotKey(Handle, Id, (uint)modifiers | Native.MOD_NOREPEAT, (uint)key);
            return registered;
        }

        public void Unregister()
        {
            if (registered) Native.UnregisterHotKey(Handle, Id);
            registered = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_HOTKEY && m.WParam.ToInt32() == Id) Pressed?.Invoke();
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            Unregister();
            DestroyHandle();
        }

        public static string Describe(int modifiers, int key)
        {
            var parts = new List<string>();
            if ((modifiers & (int)Native.MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((modifiers & (int)Native.MOD_ALT) != 0) parts.Add("Alt");
            if ((modifiers & (int)Native.MOD_SHIFT) != 0) parts.Add("Shift");
            if ((modifiers & (int)Native.MOD_WIN) != 0) parts.Add("Win");
            parts.Add(KeyName((Keys)key));
            return string.Join(" + ", parts);
        }

        private static string KeyName(Keys k)
        {
            if (k >= Keys.D0 && k <= Keys.D9) return ((char)('0' + (k - Keys.D0))).ToString();
            if (k >= Keys.NumPad0 && k <= Keys.NumPad9) return "Num " + (k - Keys.NumPad0);
            return k.ToString();
        }

        public static int ModifiersFrom(Keys modifierKeys)
        {
            int m = 0;
            if ((modifierKeys & Keys.Control) != 0) m |= (int)Native.MOD_CONTROL;
            if ((modifierKeys & Keys.Alt) != 0) m |= (int)Native.MOD_ALT;
            if ((modifierKeys & Keys.Shift) != 0) m |= (int)Native.MOD_SHIFT;
            return m;
        }
    }
}
