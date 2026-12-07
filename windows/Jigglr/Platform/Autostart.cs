using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Jigglr.Platform
{
    /// <summary>Starten bij inloggen via HKCU\...\Run: alleen voor deze gebruiker, dus zonder beheerdersrechten.</summary>
    internal static class Autostart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "Jigglr";

        private static string CommandFor(string exe) => $"\"{exe}\" --autostart";
        private static string Command => CommandFor(Application.ExecutablePath);

        public static bool IsEnabled
        {
            get
            {
                try
                {
                    using var key = Registry.CurrentUser.OpenSubKey(RunKey);
                    return key?.GetValue(ValueName) is string;
                }
                catch { return false; }
            }
        }

        public static bool SetEnabled(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(RunKey);
                if (enabled) key.SetValue(ValueName, Command);
                else key.DeleteValue(ValueName, false);
                return true;
            }
            catch { return false; }
        }

        /// <summary>Als de portable exe verplaatst is, wijst de autostart-regel weer naar de juiste plek.</summary>
        public static void RefreshPathIfEnabled(string exe = null)
        {
            var command = CommandFor(exe ?? Application.ExecutablePath);
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
                if (key?.GetValue(ValueName) is string current &&
                    !string.Equals(current, command, StringComparison.OrdinalIgnoreCase))
                    key.SetValue(ValueName, command);
            }
            catch { }
        }
    }
}
