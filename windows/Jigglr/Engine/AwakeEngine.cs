using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Jigglr.Core;
using Jigglr.Platform;
using Microsoft.Win32;

namespace Jigglr.Engine
{
    public enum PauseKind { None, Battery, LowBattery, Locked, UserSwitched, NoExternalDisplay, AppNotRunning, AppFrontmost }

    /// <summary>Het hart van Jigglr: houdt bij of hij aan staat, past planning en pauzeregels toe en voert de acties uit.</summary>
    internal sealed class AwakeEngine : IDisposable
    {
        private readonly Settings prefs;
        private readonly Timer timer;
        private readonly Random rng = new Random();

        public bool IsOn { get; private set; }
        public DateTime? EndDate { get; private set; }
        public bool StartedBySchedule { get; private set; }
        public PauseKind Pause { get; private set; }
        public string PauseApp { get; private set; }
        public DateTime? LastAction { get; private set; }

        public bool IsRunning => IsOn && Pause == PauseKind.None;
        public TimeSpan? Remaining => EndDate.HasValue ? EndDate.Value - DateTime.Now : (TimeSpan?)null;

        /// <summary>Na elke tik (1 s) en na elke wijziging.</summary>
        public event Action Changed;

        private DateTime sessionStart = DateTime.Now;
        private DateTime nextActionAt = DateTime.MaxValue;
        private bool screenLocked, sessionInactive, actionBusy, stateApplied;
        private Native.ExecutionState appliedState;
        private DateTime? scheduleSkipUntil;
        private long? lastAutoStopDay;
        private DateTime lastProcessCheck = DateTime.MinValue;
        private bool cachedAppRunning = true;

        public AwakeEngine(Settings prefs)
        {
            this.prefs = prefs;
            SystemEvents.SessionSwitch += OnSessionSwitch;
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
            timer = new Timer { Interval = 1000 };
            timer.Tick += (_, __) => Tick();
            timer.Start();
            if (prefs.ActivateOnLaunch) Start(null);
            Tick();
        }

        // MARK: bediening

        public void Start(TimeSpan? duration)
        {
            IsOn = true;
            StartedBySchedule = false;
            scheduleSkipUntil = null;
            EndDate = duration.HasValue ? DateTime.Now + duration.Value : (DateTime?)null;
            BeginSession();
            Tick();
        }

        public void StartUntilEndOfDay() => Start(ScheduleLogic.EndOfDay(DateTime.Now) - DateTime.Now);

        public void Stop()
        {
            // Handmatig uit tijdens een planning: blijft uit tot het einde van dat venster.
            if (prefs.ScheduleEnabled && ScheduleLogic.Window(prefs, DateTime.Now) is { } w) scheduleSkipUntil = w.End;
            IsOn = false;
            EndDate = null;
            StartedBySchedule = false;
            Tick();
        }

        public void Toggle()
        {
            if (IsOn) Stop(); else Start(null);
        }

        /// <summary>Na het wijzigen van instellingen.</summary>
        public void SettingsChanged()
        {
            stateApplied = false;
            lastProcessCheck = DateTime.MinValue;
            Tick();
        }

        // MARK: hartslag

        private void BeginSession()
        {
            sessionStart = DateTime.Now;
            double delay = prefs.StartDelay > 0 ? prefs.StartDelay : ScheduleLogic.NextInterval(prefs, rng);
            nextActionAt = DateTime.Now.AddSeconds(delay);
        }

        private void Tick()
        {
            var now = DateTime.Now;
            if (EndDate.HasValue && now >= EndDate.Value) { IsOn = false; EndDate = null; StartedBySchedule = false; }
            ApplyDailyStop(now);
            ApplySchedule(now);
            (Pause, PauseApp) = IsOn ? CurrentPause(now) : (PauseKind.None, null);
            ApplyExecutionState();
            if (IsRunning && now >= nextActionAt) PerformAction(now);
            Changed?.Invoke();
        }

        private void ApplyDailyStop(DateTime now)
        {
            if (!prefs.StopAtTimeEnabled || !IsOn) return;
            long day = ScheduleLogic.DayNumber(now);
            if (lastAutoStopDay == day) return;
            var stopAt = ScheduleLogic.DailyStop(prefs, now);
            if (now >= stopAt && sessionStart < stopAt)
            {
                lastAutoStopDay = day;
                IsOn = false; EndDate = null; StartedBySchedule = false;
            }
        }

        private void ApplySchedule(DateTime now)
        {
            if (!prefs.ScheduleEnabled)
            {
                if (StartedBySchedule) { IsOn = false; EndDate = null; StartedBySchedule = false; }
                scheduleSkipUntil = null;
                return;
            }
            if (scheduleSkipUntil.HasValue && now >= scheduleSkipUntil.Value) scheduleSkipUntil = null;
            var window = ScheduleLogic.Window(prefs, now);
            if (window.HasValue)
            {
                if (!IsOn && scheduleSkipUntil == null)
                {
                    IsOn = true;
                    StartedBySchedule = true;
                    EndDate = window.Value.End;
                    BeginSession();
                }
            }
            else if (StartedBySchedule)
            {
                IsOn = false; EndDate = null; StartedBySchedule = false;
            }
        }

        private (PauseKind, string) CurrentPause(DateTime now)
        {
            if (prefs.PauseWhenLocked && screenLocked) return (PauseKind.Locked, null);
            if (sessionInactive) return (PauseKind.UserSwitched, null);

            var power = SystemInformation.PowerStatus;
            if (power.PowerLineStatus == PowerLineStatus.Offline)
            {
                if (prefs.PauseOnBattery) return (PauseKind.Battery, null);
                float level = power.BatteryLifePercent; // 0..1, of 255 als onbekend
                if (prefs.PauseOnLowBattery && level <= 1 && level * 100 < prefs.LowBatteryThreshold) return (PauseKind.LowBattery, null);
            }

            if (prefs.OnlyWithExternalDisplay && Screen.AllScreens.Length < 2) return (PauseKind.NoExternalDisplay, null);

            if (prefs.OnlyWhileAppsRunning.Count > 0)
            {
                if ((now - lastProcessCheck).TotalSeconds >= 5)
                {
                    lastProcessCheck = now;
                    cachedAppRunning = prefs.OnlyWhileAppsRunning.Any(IsProcessRunning);
                }
                if (!cachedAppRunning) return (PauseKind.AppNotRunning, null);
            }

            if (prefs.PauseWhenAppsFrontmost.Count > 0)
            {
                var front = InputSimulator.ForegroundProcessName();
                var match = front == null ? null :
                    prefs.PauseWhenAppsFrontmost.FirstOrDefault(a => string.Equals(a, front, StringComparison.OrdinalIgnoreCase));
                if (match != null) return (PauseKind.AppFrontmost, match);
            }
            return (PauseKind.None, null);
        }

        private static bool IsProcessRunning(string name)
        {
            try
            {
                var ps = Process.GetProcessesByName(name);
                bool any = ps.Length > 0;
                foreach (var p in ps) p.Dispose();
                return any;
            }
            catch { return false; }
        }

        /// <summary>Vertelt Windows dat systeem (en eventueel scherm) wakker moeten blijven.</summary>
        private void ApplyExecutionState()
        {
            var wanted = Native.ExecutionState.Continuous;
            if (IsRunning)
            {
                wanted |= Native.ExecutionState.SystemRequired;
                if (prefs.KeepDisplayOn) wanted |= Native.ExecutionState.DisplayRequired;
            }
            if (stateApplied && wanted == appliedState) return;
            Native.SetThreadExecutionState(wanted);
            appliedState = wanted;
            stateApplied = true;
        }

        // MARK: acties

        private async void PerformAction(DateTime now)
        {
            double idle = InputSimulator.UserIdleSeconds;
            if (prefs.OnlyWhenIdle && idle < 3)
            {
                nextActionAt = now.AddSeconds(Math.Max(3, ScheduleLogic.NextInterval(prefs, rng) - idle));
                return;
            }
            nextActionAt = now.AddSeconds(ScheduleLogic.NextInterval(prefs, rng));
            LastAction = now;

            // Ook in de onzichtbare modus: reset de inactiviteitsteller van Windows.
            Native.SetThreadExecutionState(appliedState | Native.ExecutionState.SystemRequired);

            if (prefs.Mode != KeepAwakeMode.Move || actionBusy) return;
            actionBusy = true;
            try { await MotionPlayer.Play(prefs, rng); }
            catch (Exception e) { Debug.WriteLine(e); }
            finally { actionBusy = false; }
        }

        // MARK: systeemgebeurtenissen

        private void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            switch (e.Reason)
            {
                case SessionSwitchReason.SessionLock: screenLocked = true; break;
                case SessionSwitchReason.SessionUnlock: screenLocked = false; break;
                case SessionSwitchReason.ConsoleDisconnect:
                case SessionSwitchReason.RemoteDisconnect: sessionInactive = true; break;
                case SessionSwitchReason.ConsoleConnect:
                case SessionSwitchReason.RemoteConnect:
                case SessionSwitchReason.SessionLogon: sessionInactive = false; break;
            }
            Tick();
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Resume) { stateApplied = false; nextActionAt = DateTime.Now.AddSeconds(5); }
        }

        public void Dispose()
        {
            timer.Stop();
            timer.Dispose();
            SystemEvents.SessionSwitch -= OnSessionSwitch;
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            Native.SetThreadExecutionState(Native.ExecutionState.Continuous);
        }
    }
}
