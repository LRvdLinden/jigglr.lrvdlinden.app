using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Jigglr.Core;
using Jigglr.Engine;
using Jigglr.Platform;

namespace Jigglr.UI
{
    /// <summary>De app zelf: icoon in het systeemvak met menu, zonder hoofdvenster (zoals de menubalk-app op de Mac).</summary>
    internal sealed class TrayApp : ApplicationContext
    {
        public Settings Prefs { get; }
        public AwakeEngine Engine { get; }

        private readonly NotifyIcon tray;
        private readonly ContextMenuStrip menu;
        private readonly HotKey hotKey = new HotKey();
        private readonly Icon iconOn, iconOff;
        private SettingsForm settingsForm;
        private bool? lastRunning;
        private string lastTooltip;

        public bool HotkeyFailed { get; private set; }

        public TrayApp(Settings prefs, bool autostarted)
        {
            Prefs = prefs;
            L.Apply(prefs.Language);
            iconOn = LoadIcon("tray-on.ico");
            iconOff = LoadIcon("tray-off.ico");

            Engine = new AwakeEngine(prefs);
            menu = new ContextMenuStrip { ShowImageMargin = false, ShowCheckMargin = true };
            menu.Opening += (_, __) => BuildMenu();
            BuildMenu();

            tray = new NotifyIcon { Icon = iconOff, ContextMenuStrip = menu, Visible = true, Text = "Jigglr" };
            tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Engine.Toggle(); };
            tray.BalloonTipClicked += (_, __) => ShowSettings();

            hotKey.Pressed += () => Engine.Toggle();
            ApplyHotkey();

            Engine.Changed += UpdateTray;
            UpdateTray();

            if (!PackageInfo.IsPackaged && (Installer.IsRunningInstalled || !Installer.InstalledCopyExists)) Autostart.RefreshPathIfEnabled();
            prefs.LaunchCount++;
            prefs.Save();

            if (!prefs.WelcomeShown)
            {
                prefs.WelcomeShown = true;
                prefs.Save();
                ShowWelcome();
            }
            else if (!autostarted && Environment.GetCommandLineArgs().Length <= 1)
            {
                // Handmatig gestart: laat even zien waar Jigglr zit.
                tray.ShowBalloonTip(4000, "Jigglr",
                    L.T("Jigglr is running in the system tray. Click the icon to switch it on or off.",
                        "Jigglr draait in het systeemvak. Klik op het icoon om hem aan of uit te zetten."), ToolTipIcon.None);
            }
        }

        // MARK: menu

        private void BuildMenu()
        {
            menu.SuspendLayout();
            menu.Items.Clear();

            var status = new ToolStripMenuItem(StatusText()) { Enabled = false, Font = new Font(menu.Font, FontStyle.Bold) };
            menu.Items.Add(status);
            if (Engine.IsOn && Engine.Remaining is { } rem)
                menu.Items.Add(new ToolStripMenuItem(L.T("Time left: ", "Nog: ") + ScheduleLogic.FormatRemaining(rem)) { Enabled = false });

            var toggle = new ToolStripMenuItem(Engine.IsOn ? L.T("Turn off", "Uitzetten") : L.T("Turn on", "Aanzetten"),
                null, (_, __) => Engine.Toggle());
            if (Prefs.HotkeyEnabled) toggle.ShortcutKeyDisplayString = HotKey.Describe(Prefs.HotkeyModifiers, Prefs.HotkeyKey);
            menu.Items.Add(toggle);

            var forItem = new ToolStripMenuItem(L.T("Turn on for", "Aanzetten voor"));
            foreach (var (minutes, label) in new[]
            {
                (15, L.T("15 minutes", "15 minuten")), (30, L.T("30 minutes", "30 minuten")),
                (60, L.T("1 hour", "1 uur")), (120, L.T("2 hours", "2 uur")),
                (240, L.T("4 hours", "4 uur")), (480, L.T("8 hours", "8 uur")),
            })
            {
                int m = minutes;
                forItem.DropDownItems.Add(label, null, (_, __) => Engine.Start(TimeSpan.FromMinutes(m)));
            }
            forItem.DropDownItems.Add(new ToolStripSeparator());
            forItem.DropDownItems.Add(L.T("Until the end of the day", "Tot het einde van de dag"), null, (_, __) => Engine.StartUntilEndOfDay());
            forItem.DropDownItems.Add(L.T("Indefinitely", "Onbeperkt"), null, (_, __) => Engine.Start(null));
            menu.Items.Add(forItem);

            menu.Items.Add(new ToolStripSeparator());

            var move = new ToolStripMenuItem(L.T("Move the mouse", "Muis bewegen"), null, (_, __) =>
            {
                Prefs.Mode = Prefs.Mode == KeepAwakeMode.Move ? KeepAwakeMode.Invisible : KeepAwakeMode.Move;
                SettingsChanged();
            }) { Checked = Prefs.Mode == KeepAwakeMode.Move };
            menu.Items.Add(move);

            var display = new ToolStripMenuItem(L.T("Keep display on", "Scherm aan houden"), null, (_, __) =>
            {
                Prefs.KeepDisplayOn = !Prefs.KeepDisplayOn;
                SettingsChanged();
            }) { Checked = Prefs.KeepDisplayOn };
            menu.Items.Add(display);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(L.T("Settings…", "Instellingen…"), null, (_, __) => ShowSettings());
            menu.Items.Add(L.T("Donate ♥", "Doneren ♥"), null, (_, __) => Open(AppInfo.Donate));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(L.T("Quit Jigglr", "Jigglr afsluiten"), null, (_, __) => ExitThread());
            menu.ResumeLayout();
        }

        public string StatusText()
        {
            if (!Engine.IsOn) return L.T("Jigglr is off", "Jigglr staat uit");
            if (Engine.Pause != PauseKind.None) return PauseText(Engine.Pause, Engine.PauseApp);
            return Engine.StartedBySchedule ? L.T("Jigglr is on (schedule)", "Jigglr staat aan (planning)")
                                            : L.T("Jigglr is on", "Jigglr staat aan");
        }

        public static string PauseText(PauseKind kind, string app) => kind switch
        {
            PauseKind.Battery => L.T("Paused: on battery", "Gepauzeerd: op batterij"),
            PauseKind.LowBattery => L.T("Paused: battery low", "Gepauzeerd: batterij bijna leeg"),
            PauseKind.Locked => L.T("Paused: screen locked", "Gepauzeerd: scherm vergrendeld"),
            PauseKind.UserSwitched => L.T("Paused: other user active", "Gepauzeerd: andere gebruiker actief"),
            PauseKind.NoExternalDisplay => L.T("Waiting for an external display", "Wacht op een extern scherm"),
            PauseKind.AppNotRunning => L.T("Waiting for a chosen app", "Wacht op een gekozen app"),
            PauseKind.AppFrontmost => L.T($"Paused: {app} is in front", $"Gepauzeerd: {app} staat vooraan"),
            _ => "",
        };

        private void UpdateTray()
        {
            bool running = Engine.IsRunning;
            if (lastRunning != running)
            {
                tray.Icon = running ? iconOn : iconOff;
                lastRunning = running;
            }
            string tip = StatusText();
            if (Prefs.ShowTimeInTooltip && Engine.IsOn && Engine.Remaining is { } rem)
                tip += " · " + ScheduleLogic.FormatRemaining(rem);
            if (tip.Length > 63) tip = tip.Substring(0, 62) + "…"; // limiet van Windows
            if (tip != lastTooltip) { tray.Text = tip; lastTooltip = tip; }
            settingsForm?.RefreshStatus();
        }

        // MARK: acties

        public void SettingsChanged()
        {
            Prefs.Normalize();
            Prefs.Save();
            Engine.SettingsChanged();
        }

        public bool ApplyHotkey()
        {
            HotkeyFailed = !hotKey.Register(Prefs.HotkeyEnabled, Prefs.HotkeyModifiers, Prefs.HotkeyKey);
            return !HotkeyFailed;
        }

        public void LanguageChanged()
        {
            L.Apply(Prefs.Language);
            SettingsChanged();
            BuildMenu();
            lastTooltip = null;
            UpdateTray();
            if (settingsForm != null && !settingsForm.IsDisposed)
            {
                var loc = settingsForm.Location;
                int tab = settingsForm.SelectedTab;
                settingsForm.Close();
                ShowSettings();
                settingsForm.StartPosition = FormStartPosition.Manual;
                settingsForm.Location = loc;
                settingsForm.SelectedTab = tab;
            }
        }

        public void ShowSettings()
        {
            if (settingsForm == null || settingsForm.IsDisposed)
            {
                settingsForm = new SettingsForm(this);
                settingsForm.FormClosed += (_, __) => settingsForm = null;
            }
            settingsForm.Show();
            if (settingsForm.WindowState == FormWindowState.Minimized) settingsForm.WindowState = FormWindowState.Normal;
            settingsForm.Activate();
            Native.SetForegroundWindow(settingsForm.Handle);
        }

        private void ShowWelcome()
        {
            using var w = new WelcomeForm(this);
            w.ShowDialog();
        }

        /// <summary>Sluit deze kopie af en start de geïnstalleerde (nadat de mutex vrij is).</summary>
        public void RestartFrom(string exe)
        {
            Installer.Launch(exe, "--installed --wait");
            ExitThread();
        }

        public static void Open(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception e) { Debug.WriteLine(e); }
        }

        public static Icon LoadIcon(string name)
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Jigglr." + name);
            return s == null ? SystemIcons.Application : new Icon(s, SystemInformation.SmallIconSize);
        }

        public static Image LoadImage(string name)
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Jigglr." + name);
            if (s == null) return null;
            var ms = new MemoryStream();
            s.CopyTo(ms);
            return Image.FromStream(ms);
        }

        protected override void ExitThreadCore()
        {
            tray.Visible = false;
            tray.Dispose();
            hotKey.Dispose();
            Engine.Dispose();
            settingsForm?.Close();
            Prefs.Save();
            base.ExitThreadCore();
        }
    }
}
