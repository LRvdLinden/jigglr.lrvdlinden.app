using System;
using System.Drawing;
using System.Windows.Forms;
using Jigglr.Core;

namespace Jigglr.UI
{
    /// <summary>Kleine bouwstenen voor de instellingenvensters, zodat alle pagina's er hetzelfde uitzien.</summary>
    internal static class Ui
    {
        public static readonly Color Accent = Color.FromArgb(0x5F, 0x50, 0xE6);
        public static readonly Color Hint = Color.FromArgb(0x6B, 0x6B, 0x78);
        public const int ContentWidth = 470;

        public static FlowLayoutPanel Page() => new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(14, 8, 14, 14),
            BackColor = SystemColors.Window,
        };

        public static Label Section(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Accent,
            Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 10f, FontStyle.Bold),
            Margin = new Padding(0, 14, 0, 4),
        };

        public static Label HintLabel(string text, int indent = 0) => new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Hint,
            MaximumSize = new Size(ContentWidth - indent, 0),
            Margin = new Padding(indent, 0, 0, 6),
        };

        public static CheckBox Check(string text, bool value, Action<bool> set)
        {
            var c = new CheckBox { Text = text, Checked = value, AutoSize = true, Margin = new Padding(0, 3, 0, 2), MaximumSize = new Size(ContentWidth, 0) };
            c.CheckedChanged += (_, __) => set(c.Checked);
            return c;
        }

        public static RadioButton Radio(string text, bool value, Action set)
        {
            var r = new RadioButton { Text = text, Checked = value, AutoSize = true, Margin = new Padding(0, 3, 0, 0) };
            r.CheckedChanged += (_, __) => { if (r.Checked) set(); };
            return r;
        }

        public static FlowLayoutPanel Row(string label, params Control[] controls)
        {
            var p = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 2) };
            if (label != null)
                p.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 8, 0), MinimumSize = new Size(170, 0) });
            foreach (var c in controls) p.Controls.Add(c);
            return p;
        }

        public static NumericUpDown Number(int min, int max, int value, Action<int> set, int width = 70)
        {
            var n = new NumericUpDown { Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, value)), Width = width };
            n.ValueChanged += (_, __) => set((int)n.Value);
            return n;
        }

        public static Label Unit(string text) => new Label { Text = text, AutoSize = true, Margin = new Padding(4, 6, 0, 0) };

        public static ComboBox Combo<T>((T Value, string Text)[] items, T value, Action<T> set, int width = 190)
        {
            var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = width };
            foreach (var it in items) c.Items.Add(it.Text);
            int idx = Array.FindIndex(items, it => Equals(it.Value, value));
            c.SelectedIndex = idx < 0 ? 0 : idx;
            c.SelectedIndexChanged += (_, __) => { if (c.SelectedIndex >= 0) set(items[c.SelectedIndex].Value); };
            return c;
        }

        public static DateTimePicker Time(int minutes, Action<int> set)
        {
            var t = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Width = 80,
                Value = DateTime.Today.AddMinutes(minutes),
            };
            t.ValueChanged += (_, __) => set(t.Value.Hour * 60 + t.Value.Minute);
            return t;
        }

        public static LinkLabel Link(string text, string url)
        {
            var l = new LinkLabel { Text = text, AutoSize = true, LinkColor = Accent, ActiveLinkColor = Accent, Margin = new Padding(0, 3, 0, 3) };
            l.LinkClicked += (_, __) => TrayApp.Open(url);
            return l;
        }

        public static Button Button(string text, Action click)
        {
            var b = new Button { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(6, 1, 6, 1), Margin = new Padding(0, 3, 6, 3) };
            b.Click += (_, __) => click();
            return b;
        }

        public static string Seconds(int s) => s == 1 ? L.T("second", "seconde") : L.T("seconds", "seconden");
    }
}
