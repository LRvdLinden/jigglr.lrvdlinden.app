using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jigglr.Core;

// Kleine testrunner zonder externe pakketten: `dotnet run --project Jigglr.Tests`.
var failures = new List<string>();
int count = 0;

void Test(string name, Action body)
{
    count++;
    try { body(); Console.WriteLine($"  ok    {name}"); }
    catch (Exception e) { failures.Add(name); Console.WriteLine($"  FOUT  {name}: {e.Message}"); }
}

void Assert(bool cond, string msg = "assert") { if (!cond) throw new Exception(msg); }

Console.WriteLine("Jigglr-tests");

// --- Instellingen ---------------------------------------------------------
Test("standaardwaarden kloppen met de Mac-app", () =>
{
    var s = new Settings();
    Assert(s.Mode == KeepAwakeMode.Invisible);
    Assert(s.KeepDisplayOn && s.OnlyWhenIdle && s.NaturalVariation && s.ReturnToStart && s.PauseWhenLocked);
    Assert(s.MoveInterval == 60 && s.Pattern == MovePattern.Nudge && s.Range == MoveRange.Small);
    Assert(s.ScheduleDays.SequenceEqual(new[] { 1, 2, 3, 4, 5 }), "werkdagen ma-vr");
    Assert(s.ScheduleStart == 540 && s.ScheduleEnd == 1050 && s.StopAtMinutes == 1080);
    Assert(s.HotkeyEnabled && s.HotkeyKey == 0x4A && s.HotkeyModifiers == 3, "Ctrl+Alt+J");
});

Test("JSON heen en terug behoudt alles", () =>
{
    var s = new Settings
    {
        Mode = KeepAwakeMode.Move, Pattern = MovePattern.Wander, Range = MoveRange.Full, MoveInterval = 42,
        Scroll = ScrollDirection.Both, ClickEnabled = true, Language = AppLanguage.English, ScheduleRandomOffset = true,
    };
    s.ClickPoints.Add(new ClickPoint(10, -20));
    s.OnlyWhileAppsRunning.Add("Teams");
    s.PauseWhenAppsFrontmost.Add("vlc");
    s.ScheduleDays.Remove(5);
    var r = Settings.FromJson(s.ToJson());
    Assert(r.Mode == KeepAwakeMode.Move && r.Pattern == MovePattern.Wander && r.Range == MoveRange.Full);
    Assert(r.MoveInterval == 42 && r.Scroll == ScrollDirection.Both && r.ClickEnabled && r.Language == AppLanguage.English);
    Assert(r.ClickPoints.Count == 1 && r.ClickPoints[0].X == 10 && r.ClickPoints[0].Y == -20);
    Assert(r.OnlyWhileAppsRunning.Single() == "Teams" && r.PauseWhenAppsFrontmost.Single() == "vlc");
    Assert(!r.ScheduleDays.Contains(5) && r.ScheduleDays.Count == 4);
});

Test("ontbrekende velden krijgen standaardwaarden (oudere instellingen)", () =>
{
    var r = Settings.FromJson("{\"MoveInterval\":30}");
    Assert(r.MoveInterval == 30);
    Assert(r.KeepDisplayOn && r.PauseWhenLocked && r.HotkeyEnabled, "defaults");
    Assert(r.ClickPoints != null && r.ScheduleDays.Count == 5);
});

Test("kapotte of vreemde JSON crasht niet", () =>
{
    Assert(Settings.FromJson("{niet geldig").MoveInterval == 60);
    Assert(Settings.FromJson("").MoveInterval == 60);
    var r = Settings.FromJson("{\"MoveInterval\":1,\"LowBatteryThreshold\":500,\"ScheduleEnd\":99999,\"HotkeyKey\":0,\"ClickPoints\":null}");
    Assert(r.MoveInterval == 5 && r.LowBatteryThreshold == 95 && r.ScheduleEnd == 1439);
    Assert(r.HotkeyKey == 0x4A && r.ClickPoints != null);
});

Test("opslaan en laden via bestand", () =>
{
    var dir = Path.Combine(Path.GetTempPath(), "jigglr-test-" + Guid.NewGuid().ToString("N"));
    var file = Path.Combine(dir, "settings.json");
    var s = new Settings { MoveInterval = 77 };
    s.Save(file);
    s.MoveInterval = 78;
    s.Save(file); // overschrijven
    Assert(Settings.Load(file).MoveInterval == 78);
    Assert(Settings.Load(Path.Combine(dir, "bestaat-niet.json")).MoveInterval == 60);
    Directory.Delete(dir, true);
});

// --- Planning --------------------------------------------------------------
var monday = new DateTime(2026, 12, 7); // maandag
Test("planningsvenster binnen werktijd", () =>
{
    var s = new Settings { ScheduleEnabled = true };
    Assert(ScheduleLogic.Window(s, monday.AddHours(10)) is { } w && w.Start == monday.AddHours(9) && w.End == monday.AddHours(17.5));
    Assert(ScheduleLogic.Window(s, monday.AddHours(8.99)) == null, "voor start");
    Assert(ScheduleLogic.Window(s, monday.AddHours(17.5)) == null, "eind is exclusief");
    Assert(ScheduleLogic.Window(s, monday.AddDays(5).AddHours(10)) == null, "zaterdag");
    s.ScheduleEnd = s.ScheduleStart;
    Assert(ScheduleLogic.Window(s, monday.AddHours(10)) == null, "leeg venster");
});

Test("natuurlijke planning wijkt 1-5 minuten af, vast per dag", () =>
{
    var seen = new HashSet<double>();
    for (long d = 0; d < 400; d++)
    {
        var o = ScheduleLogic.RandomOffset(true, d);
        Assert(Math.Abs(o.TotalMinutes) >= 1 && Math.Abs(o.TotalMinutes) <= 5, $"buiten bereik: {o}");
        Assert(o == ScheduleLogic.RandomOffset(true, d), "niet stabiel");
        seen.Add(o.TotalMinutes);
    }
    Assert(seen.Count >= 6, "te weinig variatie");
    Assert(ScheduleLogic.RandomOffset(false, 12) == TimeSpan.Zero);
});

Test("dagelijkse stop en einde van de dag", () =>
{
    var s = new Settings { StopAtMinutes = 18 * 60 };
    Assert(ScheduleLogic.DailyStop(s, monday.AddHours(12)) == monday.AddHours(18));
    Assert(ScheduleLogic.EndOfDay(monday.AddHours(23.9)) == monday.AddDays(1));
});

Test("interval met variatie blijft binnen ±25%", () =>
{
    var s = new Settings { MoveInterval = 100 };
    var rng = new Random(3);
    for (int i = 0; i < 1000; i++) { var v = ScheduleLogic.NextInterval(s, rng); Assert(v >= 75 && v <= 125, v.ToString()); }
    s.NaturalVariation = false;
    Assert(ScheduleLogic.NextInterval(s, rng) == 100);
});

Test("tijdnotatie", () =>
{
    Assert(ScheduleLogic.FormatRemaining(TimeSpan.FromSeconds(299)) == "4:59");
    Assert(ScheduleLogic.FormatRemaining(new TimeSpan(1, 5, 9)) == "1:05:09");
    Assert(ScheduleLogic.FormatRemaining(TimeSpan.FromSeconds(-5)) == "0:00");
    Assert(ScheduleLogic.FormatClock(17 * 60 + 5) == "17:05");
});

// --- Bewegingspatronen ------------------------------------------------------
var desk = new RectD(0, 0, 1920, 1080);
var start = new PointD(800, 500);
foreach (MovePattern pat in Enum.GetValues(typeof(MovePattern)))
foreach (MoveRange range in Enum.GetValues(typeof(MoveRange)))
foreach (bool natural in new[] { false, true })
{
    Test($"pad {pat}/{range}/{(natural ? "natuurlijk" : "strak")}", () =>
    {
        var rng = new Random(42);
        for (int run = 0; run < 50; run++)
        {
            var path = Patterns.Path(start, pat, range, natural, desk, rng);
            Assert(path.Count > 0, "leeg pad");
            Assert(path.All(p => p.X >= 0 && p.X < 1920 && p.Y >= 0 && p.Y < 1080), "buiten het scherm");
            double limit = range == MoveRange.Full ? double.MaxValue : (Patterns.Distance(range).Value * 2.2 + 4);
            Assert(path.All(p => PointD.Distance(p, start) <= limit), $"te ver: {path.Max(p => PointD.Distance(p, start)):0.0} > {limit}");
            if (pat is MovePattern.Nudge or MovePattern.Zigzag)
                Assert(PointD.Distance(path.Last(), start) < 0.001, "eindigt niet op startpunt");
        }
    });
}

Test("klein bereik beweegt echt (minstens 1 pixel)", () =>
{
    var path = Patterns.Path(start, MovePattern.Nudge, MoveRange.Small, false, desk, new Random(1));
    Assert(PointD.Distance(path[0], start) >= 1);
});

Test("pad wordt binnen het scherm gehouden in een hoek", () =>
{
    var corner = new PointD(1919, 1079);
    var path = Patterns.Path(corner, MovePattern.Circle, MoveRange.Medium, true, desk, new Random(5));
    Assert(path.All(p => p.X <= 1919 && p.Y <= 1079 && p.X >= 0 && p.Y >= 0));
});

Test("meerdere schermen met negatieve coördinaten", () =>
{
    var multi = new RectD(-1920, -200, 1920, 1080);
    var rng = new Random(9);
    for (int i = 0; i < 200; i++)
    {
        var path = Patterns.Path(new PointD(-500, 0), MovePattern.Wander, MoveRange.Full, true, multi, rng);
        Assert(path.All(p => p.X >= -1920 && p.X < 1920 && p.Y >= -200 && p.Y < 1080));
    }
});

// --- Taal -----------------------------------------------------------------
Test("taalkeuze", () =>
{
    L.Apply(AppLanguage.Dutch);
    Assert(L.T("Turn on", "Aanzetten") == "Aanzetten");
    Assert(AppInfo.PrivacyLocalized == "https://jigglr.lrvdlinden.app/privacy/");
    L.Apply(AppLanguage.English);
    Assert(L.T("Turn on", "Aanzetten") == "Turn on");
    Assert(AppInfo.PrivacyLocalized == "https://jigglr.lrvdlinden.app/en/privacy/");
    Assert(AppInfo.SupportLocalized == "https://jigglr.lrvdlinden.app/en/support/");
});

Console.WriteLine();
Console.WriteLine(failures.Count == 0 ? $"Alle {count} tests geslaagd." : $"{failures.Count} van {count} tests mislukt.");
return failures.Count == 0 ? 0 : 1;
