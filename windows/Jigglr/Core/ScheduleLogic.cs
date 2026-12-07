using System;

namespace Jigglr.Core
{
    /// <summary>Pure rekenregels voor planning en dagelijkse stop (zonder Windows-afhankelijkheden, zodat ze testbaar zijn).</summary>
    public static class ScheduleLogic
    {
        /// <summary>Vaste willekeurige afwijking van 1 tot 5 minuten (plus of min) per dag, als 'natuurlijke planning' aan staat.</summary>
        public static TimeSpan RandomOffset(bool enabled, long seed)
        {
            if (!enabled) return TimeSpan.Zero;
            unchecked
            {
                ulong x = (ulong)seed * 0x9E3779B97F4A7C15UL;
                x ^= x >> 31;
                double minutes = 1 + (double)(x % 5);
                double sign = ((x >> 8) & 1) == 0 ? 1 : -1;
                return TimeSpan.FromMinutes(sign * minutes);
            }
        }

        public static long DayNumber(DateTime date) => (long)(date.Date - DateTime.MinValue.Date).TotalDays;

        /// <summary>Het geplande venster van vandaag als <paramref name="now"/> erbinnen valt, anders null.</summary>
        public static (DateTime Start, DateTime End)? Window(Settings s, DateTime now)
        {
            if (!s.ScheduleDays.Contains((int)now.DayOfWeek)) return null;
            if (s.ScheduleEnd <= s.ScheduleStart) return null;
            long day = DayNumber(now);
            var midnight = now.Date;
            var start = midnight.AddMinutes(s.ScheduleStart) + RandomOffset(s.ScheduleRandomOffset, day);
            var end = midnight.AddMinutes(s.ScheduleEnd) + RandomOffset(s.ScheduleRandomOffset, day * 7 + 1);
            return now >= start && now < end ? (start, end) : ((DateTime, DateTime)?)null;
        }

        /// <summary>Tijdstip waarop Jigglr vandaag automatisch stopt.</summary>
        public static DateTime DailyStop(Settings s, DateTime now) =>
            now.Date.AddMinutes(s.StopAtMinutes) + RandomOffset(s.ScheduleRandomOffset, DayNumber(now) * 3);

        /// <summary>Einde van de huidige dag (middernacht).</summary>
        public static DateTime EndOfDay(DateTime now) => now.Date.AddDays(1);

        /// <summary>Volgend interval in seconden, met ±25% variatie als 'natuurlijk' aan staat.</summary>
        public static double NextInterval(Settings s, Random rng)
        {
            double b = Math.Max(5, s.MoveInterval);
            return s.NaturalVariation ? b * (0.75 + rng.NextDouble() * 0.5) : b;
        }

        /// <summary>"1:05:09" of "4:59".</summary>
        public static string FormatRemaining(TimeSpan t)
        {
            if (t < TimeSpan.Zero) t = TimeSpan.Zero;
            int h = (int)t.TotalHours;
            return h > 0 ? $"{h}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
        }

        public static string FormatClock(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";
    }
}
