using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Jigglr.Core
{
    public enum KeepAwakeMode { Invisible, Move }
    public enum MovePattern { Nudge, Circle, Zigzag, Wander }
    public enum MoveRange { Small, Medium, Full }
    public enum ScrollDirection { Off, Vertical, Horizontal, Both }
    public enum AppLanguage { System, Dutch, English }

    [DataContract]
    public sealed class ClickPoint
    {
        [DataMember] public int X { get; set; }
        [DataMember] public int Y { get; set; }
        public ClickPoint() { }
        public ClickPoint(int x, int y) { X = x; Y = y; }
        public override string ToString() => $"{X}, {Y}";
    }

    /// <summary>Alle instellingen. Wordt als JSON opgeslagen in %APPDATA%\Jigglr\settings.json.</summary>
    [DataContract]
    public sealed class Settings
    {
        // Wakker houden
        [DataMember] public KeepAwakeMode Mode { get; set; }
        [DataMember] public bool KeepDisplayOn { get; set; }
        [DataMember] public bool ActivateOnLaunch { get; set; }

        // Beweging
        [DataMember] public int MoveInterval { get; set; }      // seconden
        [DataMember] public int StartDelay { get; set; }        // seconden
        [DataMember] public MovePattern Pattern { get; set; }
        [DataMember] public MoveRange Range { get; set; }
        [DataMember] public bool OnlyWhenIdle { get; set; }
        [DataMember] public bool NaturalVariation { get; set; }
        [DataMember] public bool ReturnToStart { get; set; }
        [DataMember] public bool SilentKeyPress { get; set; }
        [DataMember] public ScrollDirection Scroll { get; set; }
        [DataMember] public bool ClickEnabled { get; set; }
        [DataMember] public List<ClickPoint> ClickPoints { get; set; }

        // Stoppen en planning
        [DataMember] public bool StopAtTimeEnabled { get; set; }
        [DataMember] public int StopAtMinutes { get; set; }     // minuten na middernacht
        [DataMember] public bool ScheduleEnabled { get; set; }
        [DataMember] public List<int> ScheduleDays { get; set; } // DayOfWeek (0 = zondag)
        [DataMember] public int ScheduleStart { get; set; }
        [DataMember] public int ScheduleEnd { get; set; }
        [DataMember] public bool ScheduleRandomOffset { get; set; }

        // Pauzeren
        [DataMember] public bool PauseOnBattery { get; set; }
        [DataMember] public bool PauseOnLowBattery { get; set; }
        [DataMember] public int LowBatteryThreshold { get; set; }
        [DataMember] public bool PauseWhenLocked { get; set; }
        [DataMember] public bool OnlyWithExternalDisplay { get; set; }
        [DataMember] public List<string> OnlyWhileAppsRunning { get; set; }   // procesnamen zonder .exe
        [DataMember] public List<string> PauseWhenAppsFrontmost { get; set; }

        // Algemeen
        [DataMember] public bool HotkeyEnabled { get; set; }
        [DataMember] public int HotkeyModifiers { get; set; }   // MOD_ALT=1, MOD_CONTROL=2, MOD_SHIFT=4, MOD_WIN=8
        [DataMember] public int HotkeyKey { get; set; }         // virtual-key code
        [DataMember] public bool ShowTimeInTooltip { get; set; }
        [DataMember] public AppLanguage Language { get; set; }
        [DataMember] public bool WelcomeShown { get; set; }
        [DataMember] public int LaunchCount { get; set; }
        [DataMember] public bool DeclinedInstall { get; set; }

        public const int DefaultHotkeyModifiers = 2 | 1; // Ctrl + Alt
        public const int DefaultHotkeyKey = 0x4A;        // J

        public Settings() { ApplyDefaults(); }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext _) => ApplyDefaults();

        [OnDeserialized]
        private void OnDeserialized(StreamingContext _) => Normalize();

        private void ApplyDefaults()
        {
            Mode = KeepAwakeMode.Invisible;
            KeepDisplayOn = true;
            ActivateOnLaunch = false;
            MoveInterval = 60;
            StartDelay = 0;
            Pattern = MovePattern.Nudge;
            Range = MoveRange.Small;
            OnlyWhenIdle = true;
            NaturalVariation = true;
            ReturnToStart = true;
            SilentKeyPress = false;
            Scroll = ScrollDirection.Off;
            ClickEnabled = false;
            ClickPoints = new List<ClickPoint>();
            StopAtTimeEnabled = false;
            StopAtMinutes = 18 * 60;
            ScheduleEnabled = false;
            ScheduleDays = new List<int> { 1, 2, 3, 4, 5 };
            ScheduleStart = 9 * 60;
            ScheduleEnd = 17 * 60 + 30;
            ScheduleRandomOffset = false;
            PauseOnBattery = false;
            PauseOnLowBattery = false;
            LowBatteryThreshold = 20;
            PauseWhenLocked = true;
            OnlyWithExternalDisplay = false;
            OnlyWhileAppsRunning = new List<string>();
            PauseWhenAppsFrontmost = new List<string>();
            HotkeyEnabled = true;
            HotkeyModifiers = DefaultHotkeyModifiers;
            HotkeyKey = DefaultHotkeyKey;
            ShowTimeInTooltip = true;
            Language = AppLanguage.System;
            WelcomeShown = false;
            LaunchCount = 0;
            DeclinedInstall = false;
        }

        /// <summary>Herstelt waarden buiten bereik (bijv. na handmatig bewerken van het bestand).</summary>
        public void Normalize()
        {
            MoveInterval = Clamp(MoveInterval, 5, 3600);
            StartDelay = Clamp(StartDelay, 0, 3600);
            StopAtMinutes = Clamp(StopAtMinutes, 0, 24 * 60 - 1);
            ScheduleStart = Clamp(ScheduleStart, 0, 24 * 60 - 1);
            ScheduleEnd = Clamp(ScheduleEnd, 0, 24 * 60 - 1);
            LowBatteryThreshold = Clamp(LowBatteryThreshold, 5, 95);
            ClickPoints ??= new List<ClickPoint>();
            ScheduleDays ??= new List<int>();
            OnlyWhileAppsRunning ??= new List<string>();
            PauseWhenAppsFrontmost ??= new List<string>();
            if (HotkeyKey == 0) { HotkeyKey = DefaultHotkeyKey; HotkeyModifiers = DefaultHotkeyModifiers; }
        }

        private static int Clamp(int v, int min, int max) => v < min ? min : v > max ? max : v;

        // MARK: opslaan / laden

        public static string DefaultPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jigglr", "settings.json");

        public string ToJson()
        {
            var ser = new DataContractJsonSerializer(typeof(Settings));
            using var ms = new MemoryStream();
            ser.WriteObject(ms, this);
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        public static Settings FromJson(string json)
        {
            try
            {
                var ser = new DataContractJsonSerializer(typeof(Settings));
                using var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var s = ser.ReadObject(ms) as Settings ?? new Settings();
                s.Normalize();
                return s;
            }
            catch
            {
                return new Settings();
            }
        }

        public static Settings Load(string path = null)
        {
            path ??= DefaultPath;
            try { return File.Exists(path) ? FromJson(File.ReadAllText(path, Encoding.UTF8)) : new Settings(); }
            catch { return new Settings(); }
        }

        public void Save(string path = null)
        {
            path ??= DefaultPath;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var tmp = path + ".tmp";
                File.WriteAllText(tmp, ToJson(), new UTF8Encoding(false));
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch
            {
                // Opslaan mag de app nooit laten crashen.
            }
        }
    }
}
