import Foundation
import Observation

enum KeepAwakeMode: String, CaseIterable, Identifiable {
    /// Alleen slaap blokkeren, cursor blijft stil. Geen toestemming nodig.
    case invisible
    /// Slaap blokkeren én de muis af en toe bewegen. Vraagt Toegankelijkheid.
    case move
    var id: String { rawValue }
}

enum MovePattern: String, CaseIterable, Identifiable {
    case nudge, circle, zigzag, wander
    var id: String { rawValue }
}

enum MoveRange: String, CaseIterable, Identifiable {
    case small, medium, full
    var id: String { rawValue }
    /// Maximale afstand in punten vanaf de huidige positie (full = heel scherm).
    var distance: Double? {
        switch self { case .small: 4; case .medium: 60; case .full: nil }
    }
}

enum MenuBarSymbol: String, CaseIterable, Identifiable {
    case rays = "cursorarrow.rays"
    case mouse = "computermouse"
    case cursor = "cursorarrow.motionlines"
    case cup = "cup.and.saucer"
    case eye = "eye"
    case bolt = "bolt"
    case sun = "sun.max"
    case moon = "moon.zzz"
    case wave = "waveform.path"
    var id: String { rawValue }
    func name(active: Bool) -> String {
        switch self {
        case .rays: return active ? "cursorarrow.rays" : "cursorarrow"
        case .cursor: return active ? "cursorarrow.motionlines" : "cursorarrow"
        case .wave: return active ? "waveform.path" : "minus"
        case .moon: return active ? "moon.zzz.fill" : "moon.zzz"
        default: return active ? rawValue + ".fill" : rawValue
        }
    }
}

/// Alle instellingen; slaat zichzelf op in UserDefaults.
@MainActor @Observable
final class Preferences {
    static let shared = Preferences()
    private let d = UserDefaults.standard

    // Wakker houden
    var mode: KeepAwakeMode { didSet { d.set(mode.rawValue, forKey: "awake.mode") } }
    var keepDisplayOn: Bool { didSet { d.set(keepDisplayOn, forKey: "awake.keepDisplayOn") } }
    var activateOnLaunch: Bool { didSet { d.set(activateOnLaunch, forKey: "awake.activateOnLaunch") } }

    // Beweging
    var moveInterval: Int { didSet { d.set(moveInterval, forKey: "move.interval") } }
    var startDelay: Int { didSet { d.set(startDelay, forKey: "move.startDelay") } }
    var pattern: MovePattern { didSet { d.set(pattern.rawValue, forKey: "move.pattern") } }
    var range: MoveRange { didSet { d.set(range.rawValue, forKey: "move.range") } }
    var onlyWhenIdle: Bool { didSet { d.set(onlyWhenIdle, forKey: "move.onlyWhenIdle") } }
    var naturalVariation: Bool { didSet { d.set(naturalVariation, forKey: "move.natural") } }
    var returnToStart: Bool { didSet { d.set(returnToStart, forKey: "move.returnToStart") } }
    var silentKeyPress: Bool { didSet { d.set(silentKeyPress, forKey: "move.silentKey") } }
    var scroll: ScrollDirection { didSet { d.set(scroll.rawValue, forKey: "move.scroll") } }
    var clickEnabled: Bool { didSet { d.set(clickEnabled, forKey: "move.click") } }
    var clickPoints: [ClickPoint] { didSet { save(clickPoints, "move.clickPoints") } }

    // Stoppen en planning
    var stopAtTimeEnabled: Bool { didSet { d.set(stopAtTimeEnabled, forKey: "stop.atTime") } }
    var stopAtMinutes: Int { didSet { d.set(stopAtMinutes, forKey: "stop.atMinutes") } }
    var scheduleEnabled: Bool { didSet { d.set(scheduleEnabled, forKey: "schedule.enabled") } }
    var scheduleDays: Set<Int> { didSet { d.set(Array(scheduleDays), forKey: "schedule.days") } }
    var scheduleStart: Int { didSet { d.set(scheduleStart, forKey: "schedule.start") } }
    var scheduleEnd: Int { didSet { d.set(scheduleEnd, forKey: "schedule.end") } }
    var scheduleRandomOffset: Bool { didSet { d.set(scheduleRandomOffset, forKey: "schedule.random") } }

    // Pauzeren en voorwaarden
    var pauseOnBattery: Bool { didSet { d.set(pauseOnBattery, forKey: "pause.battery") } }
    var pauseOnLowBattery: Bool { didSet { d.set(pauseOnLowBattery, forKey: "pause.lowBattery") } }
    var lowBatteryThreshold: Int { didSet { d.set(lowBatteryThreshold, forKey: "pause.lowBatteryThreshold") } }
    var pauseWhenLocked: Bool { didSet { d.set(pauseWhenLocked, forKey: "pause.locked") } }
    var onlyWithExternalDisplay: Bool { didSet { d.set(onlyWithExternalDisplay, forKey: "pause.externalDisplay") } }
    var onlyWhileAppsRunning: [AppRef] { didSet { save(onlyWhileAppsRunning, "pause.onlyWhileRunning") } }
    var pauseWhenAppsFrontmost: [AppRef] { didSet { save(pauseWhenAppsFrontmost, "pause.whenFrontmost") } }

    // Algemeen
    var hotkeyEnabled: Bool { didSet { d.set(hotkeyEnabled, forKey: "hotkey.enabled"); HotKeyCenter.shared.sync() } }
    var hotkey: HotKeyCombo { didSet { save(hotkey, "hotkey.combo"); HotKeyCenter.shared.sync() } }
    var menuBarSymbol: MenuBarSymbol { didSet { d.set(menuBarSymbol.rawValue, forKey: "ui.menuBarSymbol") } }
    var showTimeInMenuBar: Bool { didSet { d.set(showTimeInMenuBar, forKey: "ui.showTime") } }

    private init() {
        d.register(defaults: [
            "awake.mode": KeepAwakeMode.invisible.rawValue,
            "awake.keepDisplayOn": true,
            "move.interval": 60,
            "move.startDelay": 0,
            "move.pattern": MovePattern.nudge.rawValue,
            "move.range": MoveRange.small.rawValue,
            "move.onlyWhenIdle": true,
            "move.natural": true,
            "move.returnToStart": true,
            "move.scroll": ScrollDirection.off.rawValue,
            "stop.atMinutes": 18 * 60,
            "schedule.days": [2, 3, 4, 5, 6],
            "schedule.start": 9 * 60,
            "schedule.end": 17 * 60 + 30,
            "pause.lowBatteryThreshold": 20,
            "pause.locked": true,
            "hotkey.enabled": true,
            "ui.menuBarSymbol": MenuBarSymbol.rays.rawValue,
            "ui.showTime": true,
        ])
        mode = KeepAwakeMode(rawValue: d.string(forKey: "awake.mode") ?? "") ?? .invisible
        keepDisplayOn = d.bool(forKey: "awake.keepDisplayOn")
        activateOnLaunch = d.bool(forKey: "awake.activateOnLaunch")
        moveInterval = max(5, d.integer(forKey: "move.interval"))
        startDelay = d.integer(forKey: "move.startDelay")
        pattern = MovePattern(rawValue: d.string(forKey: "move.pattern") ?? "") ?? .nudge
        range = MoveRange(rawValue: d.string(forKey: "move.range") ?? "") ?? .small
        onlyWhenIdle = d.bool(forKey: "move.onlyWhenIdle")
        naturalVariation = d.bool(forKey: "move.natural")
        returnToStart = d.bool(forKey: "move.returnToStart")
        silentKeyPress = d.bool(forKey: "move.silentKey")
        scroll = ScrollDirection(rawValue: d.string(forKey: "move.scroll") ?? "") ?? .off
        clickEnabled = d.bool(forKey: "move.click")
        clickPoints = Self.load("move.clickPoints") ?? []
        stopAtTimeEnabled = d.bool(forKey: "stop.atTime")
        stopAtMinutes = d.integer(forKey: "stop.atMinutes")
        scheduleEnabled = d.bool(forKey: "schedule.enabled")
        scheduleDays = Set((d.array(forKey: "schedule.days") as? [Int]) ?? [2, 3, 4, 5, 6])
        scheduleStart = d.integer(forKey: "schedule.start")
        scheduleEnd = d.integer(forKey: "schedule.end")
        scheduleRandomOffset = d.bool(forKey: "schedule.random")
        pauseOnBattery = d.bool(forKey: "pause.battery")
        pauseOnLowBattery = d.bool(forKey: "pause.lowBattery")
        lowBatteryThreshold = d.integer(forKey: "pause.lowBatteryThreshold")
        pauseWhenLocked = d.bool(forKey: "pause.locked")
        onlyWithExternalDisplay = d.bool(forKey: "pause.externalDisplay")
        onlyWhileAppsRunning = Self.load("pause.onlyWhileRunning") ?? []
        pauseWhenAppsFrontmost = Self.load("pause.whenFrontmost") ?? []
        hotkeyEnabled = d.bool(forKey: "hotkey.enabled")
        hotkey = Self.load("hotkey.combo") ?? .default
        menuBarSymbol = MenuBarSymbol(rawValue: d.string(forKey: "ui.menuBarSymbol") ?? "") ?? .rays
        showTimeInMenuBar = d.bool(forKey: "ui.showTime")
    }

    private func save<T: Encodable>(_ value: T, _ key: String) {
        d.set(try? JSONEncoder().encode(value), forKey: key)
    }

    private static func load<T: Decodable>(_ key: String) -> T? {
        guard let data = UserDefaults.standard.data(forKey: key) else { return nil }
        return try? JSONDecoder().decode(T.self, from: data)
    }
}

enum ScrollDirection: String, CaseIterable, Identifiable {
    case off, vertical, horizontal, both
    var id: String { rawValue }
}

/// Een klikpositie in globale schermcoördinaten (oorsprong linksboven, zoals CGEvent).
struct ClickPoint: Codable, Hashable, Identifiable {
    var id = UUID()
    var x: Double
    var y: Double
}

/// Een app, onthouden via bundle ID.
struct AppRef: Codable, Hashable, Identifiable {
    var bundleID: String
    var name: String
    var id: String { bundleID }
}
