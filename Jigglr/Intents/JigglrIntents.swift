import AppIntents

struct StartJigglrIntent: AppIntent {
    static var title: LocalizedStringResource = "Start Jigglr"
    static var description = IntentDescription("Keeps your Mac awake, optionally for a number of minutes.")

    @Parameter(title: "Minutes", description: "Leave empty to keep your Mac awake until you stop.")
    var minutes: Int?

    static var parameterSummary: some ParameterSummary {
        Summary("Keep awake for \(\.$minutes) minutes")
    }

    @MainActor
    func perform() async throws -> some IntentResult {
        if let minutes, minutes > 0 {
            AwakeEngine.shared.start(for: TimeInterval(minutes * 60))
        } else {
            AwakeEngine.shared.start(for: nil)
        }
        return .result()
    }
}

struct StopJigglrIntent: AppIntent {
    static var title: LocalizedStringResource = "Stop Jigglr"
    static var description = IntentDescription("Lets your Mac sleep again.")

    @MainActor
    func perform() async throws -> some IntentResult {
        AwakeEngine.shared.stop()
        return .result()
    }
}

struct ToggleJigglrIntent: AppIntent {
    static var title: LocalizedStringResource = "Toggle Jigglr"
    static var description = IntentDescription("Turns Jigglr on or off.")

    @MainActor
    func perform() async throws -> some IntentResult & ReturnsValue<Bool> {
        AwakeEngine.shared.toggle()
        return .result(value: AwakeEngine.shared.isOn)
    }
}

struct JigglrShortcuts: AppShortcutsProvider {
    static var appShortcuts: [AppShortcut] {
        AppShortcut(intent: StartJigglrIntent(),
                    phrases: ["Start \(.applicationName)", "Keep my Mac awake with \(.applicationName)"],
                    shortTitle: "Start", systemImageName: "computermouse.fill")
        AppShortcut(intent: StopJigglrIntent(),
                    phrases: ["Stop \(.applicationName)"],
                    shortTitle: "Stop", systemImageName: "computermouse")
        AppShortcut(intent: ToggleJigglrIntent(),
                    phrases: ["Toggle \(.applicationName)"],
                    shortTitle: "Toggle", systemImageName: "switch.2")
    }
}
