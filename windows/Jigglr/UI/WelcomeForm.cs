using System.Drawing;
using System.Windows.Forms;
using Jigglr.Core;
using Jigglr.Platform;

namespace Jigglr.UI
{
    /// <summary>Welkomstscherm bij de eerste start: 2 pagina's, net als op de Mac.</summary>
    internal sealed class WelcomeForm : Form
    {
        private readonly TrayApp app;
        private readonly Panel body;
        private readonly Button next, back;
        private int page;

        public WelcomeForm(TrayApp app)
        {
            this.app = app;
            Text = L.T("Welcome to Jigglr", "Welkom bij Jigglr");
            Icon = TrayApp.LoadIcon("jigglr.ico");
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(500, 500);
            BackColor = Color.FromArgb(0xF7, 0xF6, 0xFF);

            body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 0) };
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(16, 12, 16, 12) };
            next = new Button { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(12, 4, 12, 4), FlatStyle = FlatStyle.Flat, BackColor = Ui.Accent, ForeColor = Color.White };
            next.FlatAppearance.BorderSize = 0;
            next.Click += (_, __) => { if (page == 0) Show(1); else Finish(); };
            back = new Button { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 4, 8, 4), Text = L.T("Back", "Terug") };
            back.Click += (_, __) => Show(0);
            footer.Controls.Add(next);
            footer.Controls.Add(back);
            AcceptButton = next;

            Controls.Add(body);
            Controls.Add(footer);
            Show(0);
        }

        private void Show(int p)
        {
            page = p;
            body.Controls.Clear();
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            body.Controls.Add(flow);
            back.Visible = p == 1;
            next.Text = p == 0 ? L.T("Continue", "Verder") : L.T("Start using Jigglr", "Jigglr gebruiken");

            if (p == 0)
            {
                flow.Controls.Add(new PictureBox { Image = TrayApp.LoadImage("logo.png"), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(88, 88), Margin = new Padding(0, 4, 0, 8) });
                flow.Controls.Add(Title(L.T("Welcome to Jigglr", "Welkom bij Jigglr")));
                flow.Controls.Add(Text2(L.T("Jigglr keeps your PC awake and your status active, right from the system tray.",
                                            "Jigglr houdt je pc wakker en je status actief, gewoon vanuit het systeemvak.")));
                flow.Controls.Add(Feature(L.T("Lives in the system tray", "Woont in het systeemvak"),
                    L.T("Click the pointer icon at the bottom right to start or stop. Right-click for more options.",
                        "Klik op het cursor-icoon rechtsonder om te starten of te stoppen. Rechtsklik voor meer opties.")));
                flow.Controls.Add(Feature(L.T("Timers and schedules", "Timers en planning"),
                    L.T("Stay awake for a while, until a set time or during your work hours.",
                        "Blijf een tijdje wakker, tot een vaste tijd of tijdens je werkuren.")));
                flow.Controls.Add(Feature(L.T("Keyboard shortcut", "Sneltoets"),
                    L.T($"Toggle Jigglr anywhere with {HotKey.Describe(app.Prefs.HotkeyModifiers, app.Prefs.HotkeyKey)}.",
                        $"Zet Jigglr overal aan of uit met {HotKey.Describe(app.Prefs.HotkeyModifiers, app.Prefs.HotkeyKey)}.")));
            }
            else
            {
                flow.Controls.Add(Title(L.T("How should Jigglr keep you awake?", "Hoe moet Jigglr je wakker houden?")));
                flow.Controls.Add(Text2(L.T("You can change this any time in the menu.", "Je kunt dit altijd aanpassen in het menu.")));
                flow.Controls.Add(Ui.Radio(L.T("Invisible: only prevent sleep", "Onzichtbaar: alleen slaapstand voorkomen"),
                    app.Prefs.Mode == KeepAwakeMode.Invisible, () => { app.Prefs.Mode = KeepAwakeMode.Invisible; app.SettingsChanged(); }));
                flow.Controls.Add(Ui.HintLabel(L.T("The cursor stays still. Your PC won't sleep or lock.",
                                                   "De cursor blijft stil. Je pc gaat niet slapen of vergrendelen."), 18));
                flow.Controls.Add(Ui.Radio(L.T("Move the mouse now and then", "Af en toe de muis bewegen"),
                    app.Prefs.Mode == KeepAwakeMode.Move, () => { app.Prefs.Mode = KeepAwakeMode.Move; app.SettingsChanged(); }));
                flow.Controls.Add(Ui.HintLabel(L.T("Also keeps Teams, Slack and similar apps on 'available'.",
                                                   "Houdt ook Teams, Slack en dergelijke op 'beschikbaar'."), 18));
                if (!PackageInfo.IsPackaged) {
                var auto = Ui.Check(L.T("Start Jigglr when I sign in to Windows", "Jigglr starten als ik inlog bij Windows"), Autostart.IsEnabled, v => Autostart.SetEnabled(v));
                auto.Margin = new Padding(0, 14, 0, 0);
                flow.Controls.Add(auto);
                }
                flow.Controls.Add(Ui.HintLabel(L.T("Tip: Windows may hide new tray icons behind the ^ arrow. Drag Jigglr to the taskbar to keep it visible.",
                                                   "Tip: Windows verstopt nieuwe icoontjes soms achter het pijltje ^. Sleep Jigglr naar de taakbalk, dan blijft hij zichtbaar."), 0));
            }
        }

        private void Finish()
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private Label Title(string t) => new Label { Text = t, AutoSize = true, MaximumSize = new Size(440, 0), Font = new Font(Font.FontFamily, 17f, FontStyle.Bold), Margin = new Padding(0, 4, 0, 6) };

        private Label Text2(string t) => new Label { Text = t, AutoSize = true, MaximumSize = new Size(440, 0), Font = new Font(Font.FontFamily, 10.5f), ForeColor = Ui.Hint, Margin = new Padding(0, 0, 0, 14) };

        private static Control Feature(string title, string text)
        {
            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 6) };
            p.Controls.Add(new Label { Text = title, AutoSize = true, Font = new Font(SystemFonts.MessageBoxFont, FontStyle.Bold), ForeColor = Ui.Accent });
            p.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(440, 0) });
            return p;
        }
    }
}
