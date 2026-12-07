using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Jigglr.Core;
using Microsoft.Win32;

namespace Jigglr.Platform
{
    /// <summary>
    /// Installeren zonder beheerdersrechten: de exe kopieert zichzelf naar %LOCALAPPDATA%\Programs\Jigglr,
    /// maakt een snelkoppeling in het eigen Startmenu en meldt zich (alleen voor deze gebruiker) bij
    /// Instellingen &gt; Apps, zodat hij daar ook netjes te verwijderen is.
    /// </summary>
    internal static class Installer
    {
        private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Jigglr";

        public static string InstallDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Jigglr");

        public static string InstalledExe => Path.Combine(InstallDir, "Jigglr.exe");

        public static string ShortcutPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Jigglr.lnk");

        public static bool IsRunningInstalled =>
            string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(InstalledExe), StringComparison.OrdinalIgnoreCase);

        public static bool InstalledCopyExists => File.Exists(InstalledExe);

        /// <summary>Kopieert deze exe naar de installatiemap. Geeft het pad terug, of null bij een fout.</summary>
        public static string Install()
        {
            try
            {
                Directory.CreateDirectory(InstallDir);
                if (!IsRunningInstalled) CopyWithRetry(Application.ExecutablePath, InstalledExe);
                CreateShortcut(InstalledExe, ShortcutPath);
                using (var key = Registry.CurrentUser.CreateSubKey(UninstallKey))
                {
                    key.SetValue("DisplayName", "Jigglr");
                    key.SetValue("DisplayVersion", AppInfo.Version);
                    key.SetValue("Publisher", "LRvdLinden");
                    key.SetValue("DisplayIcon", InstalledExe + ",0");
                    key.SetValue("InstallLocation", InstallDir);
                    key.SetValue("URLInfoAbout", AppInfo.Website);
                    key.SetValue("HelpLink", AppInfo.Support);
                    key.SetValue("UninstallString", $"\"{InstalledExe}\" --uninstall");
                    key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    key.SetValue("EstimatedSize", (int)Math.Max(1, new FileInfo(InstalledExe).Length / 1024), RegistryValueKind.DWord);
                }
                return InstalledExe;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
                return null;
            }
        }

        private static void CopyWithRetry(string from, string to)
        {
            for (int i = 0; ; i++)
            {
                try { File.Copy(from, to, true); return; }
                catch (IOException) when (i < 10) { System.Threading.Thread.Sleep(300); }
            }
        }

        private static void CreateShortcut(string target, string lnk)
        {
            try
            {
                var type = Type.GetTypeFromProgID("WScript.Shell");
                if (type == null) return;
                dynamic shell = Activator.CreateInstance(type);
                dynamic sc = shell.CreateShortcut(lnk);
                sc.TargetPath = target;
                sc.WorkingDirectory = Path.GetDirectoryName(target);
                sc.IconLocation = target + ",0";
                sc.Description = "Jigglr";
                sc.Save();
            }
            catch (Exception e) { Debug.WriteLine(e); }
        }

        /// <summary>Haalt Jigglr volledig weg (snelkoppeling, autostart, registratie, instellingen en de exe zelf).</summary>
        public static void Uninstall(bool removeSettings)
        {
            Autostart.SetEnabled(false);
            try { if (File.Exists(ShortcutPath)) File.Delete(ShortcutPath); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false); } catch { }
            if (removeSettings)
            {
                try { Directory.Delete(Path.GetDirectoryName(Settings.DefaultPath), true); } catch { }
            }
            // De exe kan zichzelf niet wissen terwijl hij draait: laat cmd dat even later doen.
            if (Directory.Exists(InstallDir))
            {
                try
                {
                    Process.Start(new ProcessStartInfo("cmd.exe", $"/c timeout /t 2 /nobreak >nul & rmdir /s /q \"{InstallDir}\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        WindowStyle = ProcessWindowStyle.Hidden,
                    });
                }
                catch { }
            }
        }

        public static void Launch(string exe, string args = "")
        {
            try { Process.Start(new ProcessStartInfo(exe, args) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exe) }); }
            catch (Exception e) { Debug.WriteLine(e); }
        }
    }
}
