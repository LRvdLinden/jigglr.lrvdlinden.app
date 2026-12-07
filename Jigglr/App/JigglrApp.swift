import SwiftUI

@main
struct JigglrApp: App {
    @NSApplicationDelegateAdaptor(AppDelegate.self) private var appDelegate
    @AppStorage("ui.appearance") private var appearance: AppearanceSetting = .system
    @State private var engine = AwakeEngine.shared
    @State private var prefs = Preferences.shared

    var body: some Scene {
        MenuBarExtra {
            MenuPanel()
                .environment(engine)
                .environment(prefs)
                .preferredColorScheme(appearance.colorScheme)
                .tint(Theme.accent)
        } label: {
            MenuBarLabel(engine: engine, prefs: prefs)
        }
        .menuBarExtraStyle(.window)

        Settings {
            SettingsView()
                .environment(engine)
                .environment(prefs)
                .preferredColorScheme(appearance.colorScheme)
                .tint(Theme.accent)
                .reviewPrompt(isCalm: true)
        }
        .windowResizability(.contentSize)
    }
}

/// Het icoon (en optioneel de resterende tijd) in de menubalk.
struct MenuBarLabel: View {
    let engine: AwakeEngine
    let prefs: Preferences

    var body: some View {
        let symbol = Image(systemName: prefs.menuBarSymbol.name(active: engine.isRunning))
        if prefs.showTimeInMenuBar, engine.isOn, let remaining = engine.remaining {
            Text(symbol) + Text(verbatim: " " + TimeText.short(remaining))
        } else {
            symbol
        }
    }
}

enum TimeText {
    /// 1:05:09 of 4:09
    static func short(_ seconds: TimeInterval) -> String {
        let s = Int(seconds.rounded(.up))
        let h = s / 3600, m = (s % 3600) / 60, sec = s % 60
        return h > 0 ? String(format: "%d:%02d:%02d", h, m, sec) : String(format: "%d:%02d", m, sec)
    }
}
