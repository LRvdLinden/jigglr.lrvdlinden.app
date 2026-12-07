using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Jigglr.Core;
using Jigglr.Platform;
using Jigglr.UI;

namespace Jigglr
{
    internal static class Program
    {
        private const string MutexName = @"Local\app.lrvdlinden.jigglr";
        private const string ShowEventName = @"Local\app.lrvdlinden.jigglr.show";
        private const string QuitEventName = @"Local\app.lrvdlinden.jigglr.quit";

        private static bool Acquire(Mutex m, int timeoutMs)
        {
            try { return m.WaitOne(timeoutMs); }
            catch (AbandonedMutexException) { return true; }
        }

        private static void Signal(string name)
        {
            try { using var ev = EventWaitHandle.OpenExisting(name); ev.Set(); } catch { }
        }

        private static bool Ask(string text) =>
            MessageBox.Show(text, "Jigglr", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private static int Uninstall()
        {
            Application.EnableVisualStyles();
            L.Apply(Settings.Load().Language);
            if (!Ask(L.T("Remove Jigglr from this PC?", "Jigglr van deze pc verwijderen?"))) return 0;
            using var mutex = new Mutex(false, MutexName);
            if (!Acquire(mutex, 0)) { Signal(QuitEventName); Acquire(mutex, 10000); }
            bool removeSettings = Ask(L.T("Also remove your Jigglr settings?", "Ook je Jigglr-instellingen verwijderen?"));
            Installer.Uninstall(removeSettings);
            MessageBox.Show(L.T("Jigglr has been removed. Thanks for using it!", "Jigglr is verwijderd. Bedankt voor het gebruiken!"), "Jigglr");
            try { mutex.ReleaseMutex(); } catch { }
            return 0;
        }

        [STAThread]
        private static int Main(string[] args)
        {
            // Zelftest voor de build: start niets, controleert alleen of alles laadt.
            if (args.Contains("--selftest")) return SelfTest();
            if (args.Contains("--selftest-install")) return SelfTestInstall();

            if (args.Contains("--uninstall") && !PackageInfo.IsPackaged) return Uninstall();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (_, e) => Log(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) => Log(e.ExceptionObject as Exception);

            var settings = Settings.Load();
            L.Apply(settings.Language);

            using var mutex = new Mutex(false, MutexName);
            if (!Acquire(mutex, args.Contains("--wait") ? 10000 : 0))
            {
                // Jigglr draait al. Is dit een nieuw gedownloade versie naast een geïnstalleerde? Dan bijwerken aanbieden.
                if (!PackageInfo.IsPackaged && !Installer.IsRunningInstalled && Installer.InstalledCopyExists &&
                    Ask(L.T($"Jigglr is already running. Replace the installed version with this version ({AppInfo.Version})?",
                            $"Jigglr draait al. Wil je de geïnstalleerde versie vervangen door deze versie ({AppInfo.Version})?")))
                {
                    Signal(QuitEventName);
                    if (!Acquire(mutex, 10000)) return 1;
                }
                else
                {
                    Signal(ShowEventName);
                    return 0;
                }
            }

            try
            {
                // Gestart vanuit bijvoorbeeld Downloads: aanbieden om (zonder beheerdersrechten) te installeren.
                if (!PackageInfo.IsPackaged && !Installer.IsRunningInstalled && !args.Contains("--portable") &&
                    (Installer.InstalledCopyExists || !settings.DeclinedInstall))
                {
                    bool update = Installer.InstalledCopyExists;
                    bool yes = Ask(update
                        ? L.T($"Update the installed Jigglr to version {AppInfo.Version}?", $"De geïnstalleerde Jigglr bijwerken naar versie {AppInfo.Version}?")
                        : L.T("Install Jigglr for you?\n\nJigglr is placed in your own user folder and Start menu. No administrator rights are needed.\n\nChoose No to just use it from here (portable).",
                              "Jigglr voor jou installeren?\n\nJigglr komt in je eigen gebruikersmap en Startmenu. Er zijn geen beheerdersrechten nodig.\n\nKies Nee om hem gewoon vanaf hier te gebruiken (portable)."));
                    if (yes)
                    {
                        var exe = Installer.Install();
                        if (exe != null)
                        {
                            Autostart.RefreshPathIfEnabled(exe);
                            mutex.ReleaseMutex();
                            Installer.Launch(exe, update ? "" : "--installed");
                            return 0;
                        }
                        MessageBox.Show(L.T("Installing failed. Jigglr will run from its current location.", "Installeren is mislukt. Jigglr draait gewoon vanaf de huidige plek."), "Jigglr");
                    }
                    else if (!update)
                    {
                        settings.DeclinedInstall = true;
                        settings.Save();
                    }
                }
                else if (Installer.IsRunningInstalled && args.Contains("--installed"))
                {
                    Installer.Install(); // registratie bijwerken
                }

                using var app = new TrayApp(settings, args.Contains("--autostart"));

                // Tweede start (bijv. dubbelklik op de exe) opent de instellingen; een update vraagt om af te sluiten.
                var ctx = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
                using var show = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
                using var quit = new EventWaitHandle(false, EventResetMode.AutoReset, QuitEventName);
                ThreadPool.RegisterWaitForSingleObject(show, (_, __) => ctx.Post(_ => app.ShowSettings(), null), null, -1, false);
                ThreadPool.RegisterWaitForSingleObject(quit, (_, __) => ctx.Post(_ => app.ExitThread(), null), null, -1, true);

                if (args.Contains("--settings")) app.ShowSettings();
                Application.Run(app);
                return 0;
            }
            finally
            {
                try { mutex.ReleaseMutex(); } catch { }
            }
        }

        private static int SelfTest()
        {
            try
            {
                var s = Settings.FromJson(new Settings().ToJson());
                using var icon = TrayApp.LoadIcon("tray-on.ico");
                using var img = TrayApp.LoadImage("logo.png");
                if (img == null) throw new Exception("logo.png ontbreekt");
                var path = Patterns.Path(new PointD(100, 100), MovePattern.Wander, MoveRange.Medium, true, new RectD(0, 0, 1920, 1080), new Random(1));
                if (path.Count == 0) throw new Exception("leeg pad");
                Console.WriteLine($"Jigglr {AppInfo.Version} selftest OK");
                return 0;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                return 1;
            }
        }

        /// <summary>Test voor de build-machine: installeren en weer verwijderen zonder vragen.</summary>
        private static int SelfTestInstall()
        {
            try
            {
                var exe = Installer.Install();
                if (exe == null || !System.IO.File.Exists(exe)) throw new Exception("exe niet gekopieerd");
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Jigglr"))
                    if (key?.GetValue("UninstallString") as string == null) throw new Exception("geen uninstall-registratie");
                if (!System.IO.File.Exists(Installer.ShortcutPath)) throw new Exception("geen Startmenu-snelkoppeling");
                if (!Autostart.SetEnabled(true) || !Autostart.IsEnabled) throw new Exception("autostart aanzetten mislukt");
                Installer.Uninstall(false);
                if (Autostart.IsEnabled) throw new Exception("autostart niet verwijderd");
                if (System.IO.File.Exists(Installer.ShortcutPath)) throw new Exception("snelkoppeling niet verwijderd");
                return 0;
            }
            catch (Exception e)
            {
                Log(e);
                return 1;
            }
        }

        private static void Log(Exception e)
        {
            if (e == null) return;
            try
            {
                var dir = System.IO.Path.GetDirectoryName(Settings.DefaultPath);
                System.IO.Directory.CreateDirectory(dir);
                System.IO.File.AppendAllText(System.IO.Path.Combine(dir, "error.log"), $"{DateTime.Now:u} {e}\r\n\r\n");
            }
            catch { }
        }
    }
}
