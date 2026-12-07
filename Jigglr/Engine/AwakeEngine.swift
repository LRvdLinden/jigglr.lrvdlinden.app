import AppKit
import IOKit.pwr_mgt
import Observation

/// Waarom Jigglr tijdelijk niets doet terwijl hij wel aan staat.
enum PauseReason: Equatable {
    case battery, lowBattery, locked, userSwitched, noExternalDisplay, appNotRunning, appFrontmost(String)

    var text: String {
        switch self {
        case .battery: String(localized: "Paused: on battery")
        case .lowBattery: String(localized: "Paused: battery low")
        case .locked: String(localized: "Paused: screen locked")
        case .userSwitched: String(localized: "Paused: other user active")
        case .noExternalDisplay: String(localized: "Waiting for an external display")
        case .appNotRunning: String(localized: "Waiting for a chosen app")
        case .appFrontmost(let name): String(localized: "Paused: \(name) is in front")
        }
    }
}

@MainActor @Observable
final class AwakeEngine {
    static let shared = AwakeEngine()

    /// De gebruiker (of planning) wil dat Jigglr aan staat.
    private(set) var isOn = false
    private(set) var endDate: Date?
    private(set) var startedBySchedule = false
    private(set) var pauseReason: PauseReason?
    private(set) var now = Date()
    private(set) var lastActionDate: Date?
    private(set) var accessibilityGranted = InputSimulator.isTrusted

    var isRunning: Bool { isOn && pauseReason == nil }
    var needsAccessibility: Bool { Preferences.shared.mode == .move && !accessibilityGranted }
    var remaining: TimeInterval? { endDate.map { max(0, $0.timeIntervalSince(now)) } }

    private let prefs = Preferences.shared
    @ObservationIgnored private var timer: Timer?
    @ObservationIgnored private var assertionID: IOPMAssertionID = 0
    @ObservationIgnored private var hasAssertion = false
    @ObservationIgnored private var userActivityID: IOPMAssertionID = 0
    @ObservationIgnored private var assertionKeepsDisplay = false
    @ObservationIgnored private var sessionStart = Date()
    @ObservationIgnored private var nextActionAt = Date.distantFuture
    @ObservationIgnored private var actionTask: Task<Void, Never>?
    @ObservationIgnored private var screenLocked = false
    @ObservationIgnored private var sessionInactive = false
    @ObservationIgnored private var power = PowerInfo.State()
    @ObservationIgnored private var lastPowerRead = Date.distantPast
    @ObservationIgnored private var scheduleSkipUntil: Date?
    @ObservationIgnored private var lastAutoStopDay: Int?
    @ObservationIgnored private var tickCount = 0

    private init() {
        let dnc = DistributedNotificationCenter.default()
        dnc.addObserver(forName: .init("com.apple.screenIsLocked"), object: nil, queue: .main) { [weak self] _ in
            MainActor.assumeIsolated { self?.screenLocked = true; self?.tick() }
        }
        dnc.addObserver(forName: .init("com.apple.screenIsUnlocked"), object: nil, queue: .main) { [weak self] _ in
            MainActor.assumeIsolated { self?.screenLocked = false; self?.tick() }
        }
        let wnc = NSWorkspace.shared.notificationCenter
        wnc.addObserver(forName: NSWorkspace.sessionDidResignActiveNotification, object: nil, queue: .main) { [weak self] _ in
            MainActor.assumeIsolated { self?.sessionInactive = true; self?.tick() }
        }
        wnc.addObserver(forName: NSWorkspace.sessionDidBecomeActiveNotification, object: nil, queue: .main) { [weak self] _ in
            MainActor.assumeIsolated { self?.sessionInactive = false; self?.tick() }
        }
        let t = Timer(timeInterval: 1, repeats: true) { [weak self] _ in
            MainActor.assumeIsolated { self?.tick() }
        }
        t.tolerance = 0.2
        RunLoop.main.add(t, forMode: .common)
        timer = t
        if prefs.activateOnLaunch { start(for: nil) }
        tick()
    }

    // MARK: - Bediening

    func start(for duration: TimeInterval?) {
        isOn = true
        startedBySchedule = false
        scheduleSkipUntil = nil
        endDate = duration.map { Date().addingTimeInterval($0) }
        beginSession()
        tick()
    }

    func startUntilEndOfDay() {
        let cal = Calendar.current
        let end = cal.date(byAdding: .day, value: 1, to: cal.startOfDay(for: Date())) ?? Date()
        start(for: end.timeIntervalSinceNow)
    }

    func stop() {
        // Handmatig uit tijdens een planning: blijft uit tot het volgende geplande moment.
        if prefs.scheduleEnabled, let window = scheduleWindow(at: Date()) {
            scheduleSkipUntil = window.end
        }
        isOn = false
        endDate = nil
        startedBySchedule = false
        tick()
    }

    func toggle() { isOn ? stop() : start(for: nil) }

    func refreshAccessibility() { accessibilityGranted = InputSimulator.isTrusted }

    // MARK: - Hartslag

    private func beginSession() {
        sessionStart = Date()
        let delay = prefs.startDelay > 0 ? TimeInterval(prefs.startDelay) : nextInterval()
        nextActionAt = Date().addingTimeInterval(delay)
    }

    private func tick() {
        now = Date()
        tickCount += 1
        if tickCount % 5 == 0 { accessibilityGranted = InputSimulator.isTrusted }

        if let end = endDate, now >= end {
            isOn = false; endDate = nil; startedBySchedule = false
        }
        applyDailyStop()
        applySchedule()
        pauseReason = isOn ? currentPauseReason() : nil
        applyAssertion()
        if isRunning, now >= nextActionAt { performAction() }
    }

    private func applyDailyStop() {
        guard prefs.stopAtTimeEnabled, isOn else { return }
        let cal = Calendar.current
        let day = cal.ordinality(of: .day, in: .era, for: now) ?? 0
        guard lastAutoStopDay != day else { return }
        let stopAt = cal.startOfDay(for: now).addingTimeInterval(TimeInterval(prefs.stopAtMinutes * 60)
                                                                 + randomOffset(seed: day &* 3))
        if now >= stopAt, sessionStart < stopAt {
            lastAutoStopDay = day
            isOn = false; endDate = nil; startedBySchedule = false
        }
    }

    private func applySchedule() {
        guard prefs.scheduleEnabled else {
            if startedBySchedule { isOn = false; endDate = nil; startedBySchedule = false }
            scheduleSkipUntil = nil
            return
        }
        if let skip = scheduleSkipUntil, now >= skip { scheduleSkipUntil = nil }
        if let window = scheduleWindow(at: now) {
            if !isOn, scheduleSkipUntil == nil {
                isOn = true
                startedBySchedule = true
                endDate = window.end
                beginSession()
            }
        } else if startedBySchedule {
            isOn = false; endDate = nil; startedBySchedule = false
        }
    }

    /// Het geplande venster van vandaag als `date` erbinnen valt.
    func scheduleWindow(at date: Date) -> (start: Date, end: Date)? {
        let cal = Calendar.current
        guard prefs.scheduleDays.contains(cal.component(.weekday, from: date)),
              prefs.scheduleEnd > prefs.scheduleStart else { return nil }
        let day = cal.ordinality(of: .day, in: .era, for: date) ?? 0
        let midnight = cal.startOfDay(for: date)
        let start = midnight.addingTimeInterval(TimeInterval(prefs.scheduleStart * 60) + randomOffset(seed: day))
        let end = midnight.addingTimeInterval(TimeInterval(prefs.scheduleEnd * 60) + randomOffset(seed: day &* 7 &+ 1))
        return (date >= start && date < end) ? (start, end) : nil
    }

    /// Vaste willekeurige afwijking van 1 tot 5 minuten per dag (natuurlijke planning).
    private func randomOffset(seed: Int) -> TimeInterval {
        guard prefs.scheduleRandomOffset else { return 0 }
        var x = UInt64(truncatingIfNeeded: seed) &* 0x9E37_79B9_7F4A_7C15
        x ^= x >> 31
        let minutes = 1 + Double(x % 5)
        let sign: Double = (x >> 8) & 1 == 0 ? 1 : -1
        return sign * minutes * 60
    }

    private func currentPauseReason() -> PauseReason? {
        if prefs.pauseWhenLocked, screenLocked { return .locked }
        if sessionInactive { return .userSwitched }
        if now.timeIntervalSince(lastPowerRead) > 10 {
            power = PowerInfo.read(); lastPowerRead = now
        }
        if power.onBattery {
            if prefs.pauseOnBattery { return .battery }
            if prefs.pauseOnLowBattery, let level = power.level, level < prefs.lowBatteryThreshold { return .lowBattery }
        }
        if prefs.onlyWithExternalDisplay, NSScreen.screens.count < 2 { return .noExternalDisplay }
        if !prefs.onlyWhileAppsRunning.isEmpty {
            let running = Set(NSWorkspace.shared.runningApplications.compactMap(\.bundleIdentifier))
            if !prefs.onlyWhileAppsRunning.contains(where: { running.contains($0.bundleID) }) { return .appNotRunning }
        }
        if let front = NSWorkspace.shared.frontmostApplication?.bundleIdentifier,
           let match = prefs.pauseWhenAppsFrontmost.first(where: { $0.bundleID == front }) {
            return .appFrontmost(match.name)
        }
        return nil
    }

    private func applyAssertion() {
        guard isRunning else { releaseAssertion(); return }
        if hasAssertion, assertionKeepsDisplay == prefs.keepDisplayOn { return }
        releaseAssertion()
        let type = prefs.keepDisplayOn ? kIOPMAssertionTypePreventUserIdleDisplaySleep
                                       : kIOPMAssertionTypePreventUserIdleSystemSleep
        let ok = IOPMAssertionCreateWithName(type as CFString, IOPMAssertionLevel(kIOPMAssertionLevelOn),
                                             "Jigglr keeps your Mac awake" as CFString, &assertionID)
        hasAssertion = ok == kIOReturnSuccess
        assertionKeepsDisplay = prefs.keepDisplayOn
    }

    private func releaseAssertion() {
        guard hasAssertion else { return }
        IOPMAssertionRelease(assertionID)
        hasAssertion = false
    }

    // MARK: - Acties

    private func nextInterval() -> TimeInterval {
        let base = TimeInterval(prefs.moveInterval)
        return prefs.naturalVariation ? base * Double.random(in: 0.75...1.25) : base
    }

    private func performAction() {
        // Alleen als de gebruiker zelf even niets doet.
        let idle = InputSimulator.userIdleSeconds
        if prefs.onlyWhenIdle, idle < 3 {
            nextActionAt = now.addingTimeInterval(max(3, nextInterval() - idle))
            return
        }
        nextActionAt = now.addingTimeInterval(nextInterval())
        lastActionDate = now

        // Meldt activiteit aan het systeem (zoals `caffeinate -u`); werkt ook zonder toestemming.
        IOPMAssertionDeclareUserActivity("Jigglr" as CFString, kIOPMUserActiveLocal, &userActivityID)

        guard prefs.mode == .move, accessibilityGranted, actionTask == nil else { return }
        actionTask = Task { @MainActor in
            await MotionPlayer.play(prefs: prefs)
            actionTask = nil
        }
    }
}
