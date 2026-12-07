using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Jigglr.Core;
using Jigglr.Platform;

namespace Jigglr.UI
{
    internal sealed class SettingsForm : Form
    {
        private readonly TrayApp app;
        private readonly Settings p;
        private readonly TabControl tabs;
        private readonly Label statusLabel;
        private readonly Button toggleButton;
        private readonly PictureBox statusDot;
        private Label hotkeyError;

        public int SelectedTab { get => tabs.SelectedIndex; set => tabs.SelectedIndex = Math.Max(0, Math.Min(tabs.TabCount - 1, value)); }

        public SettingsForm(TrayApp app)
        {
            this.app = app;
            p = app.Prefs;

            Text = L.T("Jigglr settings", "Jigglr-instellingen");
            Icon = TrayApp.LoadIcon("jigglr.ico");
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(540, 620);
            MinimumSize = new Size(500, 450);
            MaximizeBox = false;
            ShowInTaskbar = true;

            // Bovenbalk met status en aan/uit-knop
            var header = new TableLayoutPanel { Dock = DockStyle.Top, Height = 58, ColumnCount = 3, Padding = new Padding(14, 10, 14, 6), BackColor = Color.FromArgb(0xF1, 0xEF, 0xFE) };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            statusDot = new PictureBox { Size = new Size(12, 12), Margin = new Padding(0, 13, 6, 0) };
            statusLabel = new Label { AutoSize = true, Font = new Font(Font.FontFamily, 10.5f, FontStyle.Bold), Margin = new Padding(0, 9, 0, 0) };
            toggleButton = new Button { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(10, 3, 10, 3), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Ui.Accent };
            toggleButton.FlatAppearance.BorderSize = 0;
            toggleButton.Click += (_, __) => app.Engine.Toggle();
            header.Controls.Add(statusDot, 0, 0);
            header.Controls.Add(statusLabel, 1, 0);
            header.Controls.Add(toggleButton, 2, 0);

            tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 4) };
            tabs.TabPages.Add(Tab(L.T("General", "Algemeen"), GeneralPage()));
            tabs.TabPages.Add(Tab(L.T("Movement", "Beweging"), MovementPage()));
            tabs.TabPages.Add(Tab(L.T("Schedule", "Planning"), SchedulePage()));
            tabs.TabPages.Add(Tab(L.T("Pause", "Pauzeren"), PausePage()));
            tabs.TabPages.Add(Tab(L.T("About", "Over"), AboutPage()));

            Controls.Add(tabs);
            Controls.Add(header);
            RefreshStatus();
        }

        private static TabPage Tab(string title, Control content)
        {
            var t = new TabPage(title) { UseVisualStyleBackColor = true };
            t.Controls.Add(content);
            return t;
        }

        private void Changed() => app.SettingsChanged();

        public void RefreshStatus()
        {
            if (IsDisposed) return;
            string text = app.StatusText();
            if (app.Engine.IsOn && app.Engine.Remaining is { } rem) text += "  ·  " + ScheduleLogic.FormatRemaining(rem);
            if (statusLabel.Text != text) statusLabel.Text = text;
            string btn = app.Engine.IsOn ? L.T("Turn off", "Uitzetten") : L.T("Turn on", "Aanzetten");
            if (toggleButton.Text != btn) toggleButton.Text = btn;
            var color = app.Engine.IsRunning ? Color.FromArgb(0x2E, 0xB8, 0x5C) : app.Engine.IsOn ? Color.FromArgb(0xF0, 0xA0, 0x20) : Color.FromArgb(0xA0, 0xA0, 0xA8);
            if (!(statusDot.Tag is Color c && c == color))
            {
                var bmp = new Bitmap(12, 12);
                using (var g = Graphics.FromImage(bmp))
                using (var b = new SolidBrush(color))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillEllipse(b, 0, 0, 11, 11);
                }
                statusDot.Image?.Dispose();
                statusDot.Image = bmp;
                statusDot.Tag = color;
            }
        }

        // MARK: Algemeen

        private Control GeneralPage()
        {
            var pg = Ui.Page();
            pg.Controls.Add(Ui.Section(L.T("Keep awake", "Wakker houden")));
            pg.Controls.Add(Ui.Radio(L.T("Invisible: only prevent sleep", "Onzichtbaar: alleen slaapstand voorkomen"),
                p.Mode == KeepAwakeMode.Invisible, () => { p.Mode = KeepAwakeMode.Invisible; Changed(); }));
            pg.Controls.Add(Ui.HintLabel(L.T("Your cursor stays still. Windows won't sleep or lock, but chat apps may still show you as away.",
                                             "Je cursor blijft stil. Windows gaat niet slapen of vergrendelen, maar chat-apps kunnen je nog als afwezig tonen."), 18));
            pg.Controls.Add(Ui.Radio(L.T("Move the mouse now and then", "Af en toe de muis bewegen"),
                p.Mode == KeepAwakeMode.Move, () => { p.Mode = KeepAwakeMode.Move; Changed(); }));
            pg.Controls.Add(Ui.HintLabel(L.T("Also keeps Teams, Slack and similar apps on 'available'. Set the pattern under Movement.",
                                             "Houdt ook Teams, Slack en dergelijke op 'beschikbaar'. Kies het patroon onder Beweging."), 18));
            pg.Controls.Add(Ui.Check(L.T("Keep the display on", "Scherm aan houden"), p.KeepDisplayOn, v => { p.KeepDisplayOn = v; Changed(); }));
            pg.Controls.Add(Ui.Check(L.T("Turn on when Jigglr starts", "Aanzetten zodra Jigglr start"), p.ActivateOnLaunch, v => { p.ActivateOnLaunch = v; Changed(); }));

            pg.Controls.Add(Ui.Section(L.T("Startup", "Opstarten")));
            if (PackageInfo.IsPackaged)
            {
                pg.Controls.Add(Ui.HintLabel(L.T("Turn 'Jigglr' on under Windows Settings > Apps > Startup to start it when you sign in.",
                                                 "Zet 'Jigglr' aan bij Windows-instellingen > Apps > Opstarten om hem bij het inloggen te starten.")));
                pg.Controls.Add(Ui.Button(L.T("Open startup apps", "Opstart-apps openen"), () => TrayApp.Open("ms-settings:startupapps")));
            }
            else
            {
                var auto = Ui.Check(L.T("Start Jigglr when I sign in to Windows", "Jigglr starten als ik inlog bij Windows"), Autostart.IsEnabled, _ => { });
                auto.CheckedChanged += (_, __) =>
                {
                    if (!Autostart.SetEnabled(auto.Checked)) auto.Checked = Autostart.IsEnabled;
                };
                pg.Controls.Add(auto);
                pg.Controls.Add(Ui.HintLabel(L.T("Only for your own account; no administrator rights needed.",
                                                 "Alleen voor je eigen account; er zijn geen beheerdersrechten nodig."), 18));
            }

            pg.Controls.Add(Ui.Section(L.T("Keyboard shortcut", "Sneltoets")));
            pg.Controls.Add(Ui.Check(L.T("Turn on/off with a shortcut", "Aan/uit zetten met een sneltoets"), p.HotkeyEnabled, v =>
            {
                p.HotkeyEnabled = v; Changed(); UpdateHotkeyError(app.ApplyHotkey());
            }));
            var hk = new TextBox { ReadOnly = true, Width = 190, Text = HotKey.Describe(p.HotkeyModifiers, p.HotkeyKey), BackColor = SystemColors.Window, Cursor = Cursors.Hand };
            hk.KeyDown += (_, e) =>
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                var key = e.KeyCode;
                if (key is Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin) return;
                int mods = HotKey.ModifiersFrom(e.Modifiers);
                if ((mods & ((int)Native.MOD_CONTROL | (int)Native.MOD_ALT)) == 0) return; // Ctrl of Alt verplicht
                p.HotkeyModifiers = mods;
                p.HotkeyKey = (int)key;
                hk.Text = HotKey.Describe(mods, (int)key);
                Changed();
                UpdateHotkeyError(app.ApplyHotkey());
            };
            pg.Controls.Add(Ui.Row(L.T("Shortcut:", "Sneltoets:"), hk,
                Ui.Button(L.T("Reset", "Standaard"), () =>
                {
                    p.HotkeyModifiers = Settings.DefaultHotkeyModifiers; p.HotkeyKey = Settings.DefaultHotkeyKey;
                    hk.Text = HotKey.Describe(p.HotkeyModifiers, p.HotkeyKey);
                    Changed(); UpdateHotkeyError(app.ApplyHotkey());
                })));
            pg.Controls.Add(Ui.HintLabel(L.T("Click the field and press a new combination with Ctrl or Alt.",
                                             "Klik in het veld en druk een nieuwe combinatie met Ctrl of Alt.")));
            hotkeyError = Ui.HintLabel(L.T("This shortcut is already used by another app. Choose another one.",
                                           "Deze sneltoets wordt al door een andere app gebruikt. Kies een andere."));
            hotkeyError.ForeColor = Color.Firebrick;
            pg.Controls.Add(hotkeyError);
            UpdateHotkeyError(!app.HotkeyFailed);

            pg.Controls.Add(Ui.Section(L.T("Appearance", "Weergave")));
            pg.Controls.Add(Ui.Check(L.T("Show remaining time in the tray tooltip", "Resterende tijd tonen bij het icoon"), p.ShowTimeInTooltip, v => { p.ShowTimeInTooltip = v; Changed(); }));
            pg.Controls.Add(Ui.Row(L.T("Language:", "Taal:"), Ui.Combo(new[]
            {
                (AppLanguage.System, L.T("System", "Systeem")),
                (AppLanguage.Dutch, "Nederlands"),
                (AppLanguage.English, "English"),
            }, p.Language, v => { p.Language = v; BeginInvoke(new Action(app.LanguageChanged)); }, 150)));
            pg.Controls.Add(Ui.HintLabel(L.T("Tip: drag the Jigglr icon from the hidden icons (^) to the taskbar so it is always visible.",
                                             "Tip: sleep het Jigglr-icoon uit de verborgen pictogrammen (^) naar de taakbalk, dan zie je hem altijd.")));
            return pg;
        }

        private void UpdateHotkeyError(bool ok)
        {
            if (hotkeyError != null) hotkeyError.Visible = !ok && p.HotkeyEnabled;
        }

        // MARK: Beweging

        private Control MovementPage()
        {
            var pg = Ui.Page();
            if (p.Mode != KeepAwakeMode.Move)
            {
                var note = Ui.HintLabel(L.T("These settings are used when 'Move the mouse now and then' is on (General tab or tray menu).",
                                            "Deze instellingen gelden als 'Af en toe de muis bewegen' aan staat (tab Algemeen of het menu bij het icoon)."));
                note.Margin = new Padding(0, 8, 0, 4);
                pg.Controls.Add(note);
            }

            pg.Controls.Add(Ui.Section(L.T("Timing", "Timing")));
            pg.Controls.Add(Ui.Row(L.T("Every:", "Elke:"), Ui.Number(5, 3600, p.MoveInterval, v => { p.MoveInterval = v; Changed(); }), Ui.Unit(L.T("seconds", "seconden"))));
            pg.Controls.Add(Ui.Row(L.T("First time after:", "Eerste keer na:"), Ui.Number(0, 3600, p.StartDelay, v => { p.StartDelay = v; Changed(); }), Ui.Unit(L.T("seconds (0 = same as interval)", "seconden (0 = zelfde als interval)"))));
            pg.Controls.Add(Ui.Check(L.T("Only when I'm not using the mouse or keyboard", "Alleen als ik muis en toetsenbord niet gebruik"), p.OnlyWhenIdle, v => { p.OnlyWhenIdle = v; Changed(); }));
            pg.Controls.Add(Ui.Check(L.T("Natural variation (timing and path vary slightly)", "Natuurlijke variatie (tijd en pad wisselen een beetje)"), p.NaturalVariation, v => { p.NaturalVariation = v; Changed(); }));

            pg.Controls.Add(Ui.Section(L.T("Movement", "Beweging")));
            pg.Controls.Add(Ui.Row(L.T("Pattern:", "Patroon:"), Ui.Combo(new[]
            {
                (MovePattern.Nudge, L.T("Small nudge", "Klein duwtje")),
                (MovePattern.Circle, L.T("Circle", "Cirkel")),
                (MovePattern.Zigzag, L.T("Zigzag", "Zigzag")),
                (MovePattern.Wander, L.T("Wander (like a hand)", "Dwalen (als een hand)")),
            }, p.Pattern, v => { p.Pattern = v; Changed(); })));
            pg.Controls.Add(Ui.Row(L.T("Range:", "Bereik:"), Ui.Combo(new[]
            {
                (MoveRange.Small, L.T("Tiny (a few pixels)", "Heel klein (paar pixels)")),
                (MoveRange.Medium, L.T("Medium", "Gemiddeld")),
                (MoveRange.Full, L.T("Whole screen", "Heel scherm")),
            }, p.Range, v => { p.Range = v; Changed(); })));
            pg.Controls.Add(Ui.Check(L.T("Move back to where the cursor was", "Terug naar waar de cursor stond"), p.ReturnToStart, v => { p.ReturnToStart = v; Changed(); }));
            pg.Controls.Add(Ui.Row(L.T("Scroll:", "Scrollen:"), Ui.Combo(new[]
            {
                (ScrollDirection.Off, L.T("Off", "Uit")),
                (ScrollDirection.Vertical, L.T("Up and down", "Op en neer")),
                (ScrollDirection.Horizontal, L.T("Left and right", "Links en rechts")),
                (ScrollDirection.Both, L.T("Both", "Beide")),
            }, p.Scroll, v => { p.Scroll = v; Changed(); })));
            pg.Controls.Add(Ui.Check(L.T("Silent key press (F15)", "Stille toetsaanslag (F15)"), p.SilentKeyPress, v => { p.SilentKeyPress = v; Changed(); }));
            pg.Controls.Add(Ui.HintLabel(L.T("F15 does nothing in apps, but counts as keyboard activity.",
                                             "F15 doet niets in apps, maar telt wel als toetsenbordactiviteit."), 18));

            pg.Controls.Add(Ui.Section(L.T("Clicks", "Klikken")));
            pg.Controls.Add(Ui.Check(L.T("Click at fixed positions after each movement", "Na elke beweging op vaste plekken klikken"), p.ClickEnabled, v => { p.ClickEnabled = v; Changed(); }));
            var list = new ListBox { Width = 200, Height = 70, IntegralHeight = false };
            void Reload() { list.Items.Clear(); foreach (var c in p.ClickPoints) list.Items.Add(c); }
            Reload();
            Button add = null;
            add = Ui.Button(L.T("Add position (3 s)", "Plek toevoegen (3 s)"), () =>
            {
                int left = 3;
                add.Enabled = false;
                add.Text = left.ToString();
                var t = new Timer { Interval = 1000 };
                t.Tick += (_, __) =>
                {
                    left--;
                    if (left > 0) { add.Text = left.ToString(); return; }
                    t.Stop(); t.Dispose();
                    var pos = Cursor.Position;
                    p.ClickPoints.Add(new ClickPoint(pos.X, pos.Y));
                    Changed(); Reload();
                    add.Text = L.T("Add position (3 s)", "Plek toevoegen (3 s)");
                    add.Enabled = true;
                };
                t.Start();
            });
            var remove = Ui.Button(L.T("Remove", "Verwijderen"), () =>
            {
                if (list.SelectedIndex >= 0) { p.ClickPoints.RemoveAt(list.SelectedIndex); Changed(); Reload(); }
            });
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(8, 0, 0, 0) };
            buttons.Controls.Add(add);
            buttons.Controls.Add(remove);
            pg.Controls.Add(Ui.Row(null, list, buttons));
            pg.Controls.Add(Ui.HintLabel(L.T("Press 'Add position' and put the mouse on the spot within 3 seconds.",
                                             "Klik op 'Plek toevoegen' en zet de muis binnen 3 seconden op de juiste plek.")));
            return pg;
        }

        // MARK: Planning

        private Control SchedulePage()
        {
            var pg = Ui.Page();
            pg.Controls.Add(Ui.Section(L.T("Stop automatically", "Automatisch stoppen")));
            pg.Controls.Add(Ui.Row(null,
                Ui.Check(L.T("Turn off every day at", "Elke dag uitzetten om"), p.StopAtTimeEnabled, v => { p.StopAtTimeEnabled = v; Changed(); }),
                Ui.Time(p.StopAtMinutes, v => { p.StopAtMinutes = v; Changed(); })));

            pg.Controls.Add(Ui.Section(L.T("Schedule", "Planning")));
            pg.Controls.Add(Ui.Check(L.T("Turn on automatically on these days", "Automatisch aanzetten op deze dagen"), p.ScheduleEnabled, v => { p.ScheduleEnabled = v; Changed(); }));
            var days = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(16, 2, 0, 2) };
            var culture = L.Dutch ? new System.Globalization.CultureInfo("nl-NL") : new System.Globalization.CultureInfo("en-GB");
            foreach (var d in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday })
            {
                int day = (int)d;
                var cb = new CheckBox { Text = culture.DateTimeFormat.GetAbbreviatedDayName(d), Checked = p.ScheduleDays.Contains(day), AutoSize = true, Margin = new Padding(0, 2, 6, 2) };
                cb.CheckedChanged += (_, __) =>
                {
                    p.ScheduleDays.Remove(day);
                    if (cb.Checked) p.ScheduleDays.Add(day);
                    Changed();
                };
                days.Controls.Add(cb);
            }
            pg.Controls.Add(days);
            var from = Ui.Time(p.ScheduleStart, v => { p.ScheduleStart = v; Changed(); });
            var to = Ui.Time(p.ScheduleEnd, v => { p.ScheduleEnd = v; Changed(); });
            pg.Controls.Add(Ui.Row(L.T("From:", "Van:"), from, Ui.Unit(L.T("to", "tot")), to));
            pg.Controls.Add(Ui.Check(L.T("Natural schedule (start and stop vary 1–5 minutes per day)", "Natuurlijke planning (start en stop wisselen 1–5 minuten per dag)"),
                p.ScheduleRandomOffset, v => { p.ScheduleRandomOffset = v; Changed(); }));
            pg.Controls.Add(Ui.HintLabel(L.T("If you turn Jigglr off during a scheduled period, it stays off until the next one.",
                                             "Zet je Jigglr uit tijdens een gepland blok, dan blijft hij uit tot het volgende blok.")));
            return pg;
        }

        // MARK: Pauzeren

        private Control PausePage()
        {
            var pg = Ui.Page();
            pg.Controls.Add(Ui.Section(L.T("Pause when", "Pauzeren als")));
            pg.Controls.Add(Ui.Check(L.T("The screen is locked (Win + L)", "Het scherm vergrendeld is (Win + L)"), p.PauseWhenLocked, v => { p.PauseWhenLocked = v; Changed(); }));
            pg.Controls.Add(Ui.Check(L.T("The laptop runs on battery", "De laptop op de batterij werkt"), p.PauseOnBattery, v => { p.PauseOnBattery = v; Changed(); }));
            pg.Controls.Add(Ui.Row(null,
                Ui.Check(L.T("The battery is below", "De batterij lager is dan"), p.PauseOnLowBattery, v => { p.PauseOnLowBattery = v; Changed(); }),
                Ui.Number(5, 95, p.LowBatteryThreshold, v => { p.LowBatteryThreshold = v; Changed(); }, 55), Ui.Unit("%")));

            pg.Controls.Add(Ui.Section(L.T("Only work when", "Alleen werken als")));
            pg.Controls.Add(Ui.Check(L.T("An external display is connected", "Er een extern scherm is aangesloten"), p.OnlyWithExternalDisplay, v => { p.OnlyWithExternalDisplay = v; Changed(); }));
            pg.Controls.Add(Ui.HintLabel(L.T("One of these apps is running:", "Een van deze apps draait:")));
            pg.Controls.Add(AppList(p.OnlyWhileAppsRunning));

            pg.Controls.Add(Ui.Section(L.T("Pause while in front", "Pauzeren als vooraan staat")));
            pg.Controls.Add(Ui.HintLabel(L.T("For example a game or a video call where you don't want any movement.",
                                             "Bijvoorbeeld een game of videogesprek waarin je geen beweging wilt.")));
            pg.Controls.Add(AppList(p.PauseWhenAppsFrontmost));
            return pg;
        }

        private Control AppList(List<string> target)
        {
            var list = new ListBox { Width = 200, Height = 64, IntegralHeight = false };
            void Reload() { list.Items.Clear(); foreach (var a in target) list.Items.Add(a); }
            Reload();
            var pick = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDown };
            pick.DropDown += (_, __) =>
            {
                pick.Items.Clear();
                foreach (var name in RunningAppNames()) pick.Items.Add(name);
            };
            var add = Ui.Button(L.T("Add", "Toevoegen"), () =>
            {
                var name = (pick.Text ?? "").Trim();
                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
                if (name.Length == 0 || target.Any(a => string.Equals(a, name, StringComparison.OrdinalIgnoreCase))) return;
                target.Add(name); pick.Text = ""; Changed(); Reload();
            });
            var remove = Ui.Button(L.T("Remove", "Verwijderen"), () =>
            {
                if (list.SelectedIndex >= 0) { target.RemoveAt(list.SelectedIndex); Changed(); Reload(); }
            });
            var col = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 4) };
            col.Controls.Add(Ui.Row(null, pick, add));
            col.Controls.Add(Ui.Row(null, list, remove));
            return col;
        }

        private static IEnumerable<string> RunningAppNames()
        {
            var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var proc in Process.GetProcesses())
            {
                try { if (proc.MainWindowHandle != IntPtr.Zero && proc.ProcessName != "Jigglr") names.Add(proc.ProcessName); }
                catch { }
                finally { proc.Dispose(); }
            }
            return names;
        }

        // MARK: Over

        private Control AboutPage()
        {
            var pg = Ui.Page();
            var logo = new PictureBox { Image = TrayApp.LoadImage("logo.png"), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(72, 72), Margin = new Padding(0, 14, 0, 4) };
            pg.Controls.Add(logo);
            pg.Controls.Add(new Label { Text = "Jigglr", AutoSize = true, Font = new Font(Font.FontFamily, 16f, FontStyle.Bold) });
            pg.Controls.Add(Ui.HintLabel(L.T($"Version {AppInfo.Version} for Windows", $"Versie {AppInfo.Version} voor Windows")));
            pg.Controls.Add(Ui.HintLabel(L.T("Keeps your PC awake and you 'available', without administrator rights. Free, no ads, no tracking.",
                                             "Houdt je pc wakker en jou 'beschikbaar', zonder beheerdersrechten. Gratis, zonder advertenties of tracking.")));

            pg.Controls.Add(Ui.Section(L.T("Support Jigglr", "Steun Jigglr")));
            pg.Controls.Add(Ui.HintLabel(L.T("Jigglr is free. If it helps you, a small donation is much appreciated.",
                                             "Jigglr is gratis. Heb je er iets aan, dan wordt een kleine donatie erg gewaardeerd.")));
            var donate = Ui.Button(L.T("Donate ♥", "Doneren ♥"), () => TrayApp.Open(AppInfo.Donate));
            donate.FlatStyle = FlatStyle.Flat; donate.BackColor = Ui.Accent; donate.ForeColor = Color.White; donate.FlatAppearance.BorderSize = 0;
            pg.Controls.Add(donate);

            pg.Controls.Add(Ui.Section(L.T("Links", "Links")));
            pg.Controls.Add(Ui.Link(L.T("Website", "Website"), AppInfo.WebsiteLocalized));
            if (!PackageInfo.IsPackaged)
                pg.Controls.Add(Ui.Link(L.T("Download the latest version", "Nieuwste versie downloaden"), AppInfo.DownloadLocalized));
            pg.Controls.Add(Ui.Link(L.T("Support", "Support"), AppInfo.SupportLocalized));
            pg.Controls.Add(Ui.Link(AppInfo.SupportEmail, "mailto:" + AppInfo.SupportEmail + "?subject=Jigglr%20for%20Windows%20" + AppInfo.Version));
            pg.Controls.Add(Ui.Link(L.T("Privacy", "Privacy"), AppInfo.PrivacyLocalized));
            pg.Controls.Add(Ui.Link(L.T("More apps by LRvdLinden", "Meer apps van LRvdLinden"), AppInfo.MoreApps));

            pg.Controls.Add(Ui.Section(L.T("Installation", "Installatie")));
            if (PackageInfo.IsPackaged)
            {
                pg.Controls.Add(Ui.HintLabel(L.T("Installed from the Microsoft Store; updates arrive automatically.",
                                                 "Geïnstalleerd via de Microsoft Store; updates komen automatisch.")));
            }
            else if (Installer.IsRunningInstalled)
            {
                pg.Controls.Add(Ui.HintLabel(L.T("Jigglr is installed for your account only.", "Jigglr is alleen voor jouw account geïnstalleerd.")));
                pg.Controls.Add(Ui.Button(L.T("Remove Jigglr…", "Jigglr verwijderen…"), () => Installer.Launch(Installer.InstalledExe, "--uninstall")));
            }
            else
            {
                pg.Controls.Add(Ui.HintLabel(L.T("Jigglr is running portable from: ", "Jigglr draait portable vanaf: ") + Application.ExecutablePath));
                pg.Controls.Add(Ui.Button(L.T("Install in Start menu (no admin)", "Installeren in Startmenu (zonder admin)"), () =>
                {
                    var exe = Installer.Install();
                    if (exe == null) { MessageBox.Show(L.T("Installing failed.", "Installeren is mislukt."), "Jigglr"); return; }
                    Autostart.RefreshPathIfEnabled(exe);
                    app.RestartFrom(exe);
                }));
            }

            pg.Controls.Add(Ui.HintLabel($"© {System.DateTime.Now.Year} Jigglr · LRvdLinden"));
            return pg;
        }
    }
}
