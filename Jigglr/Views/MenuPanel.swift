import SwiftUI

struct MenuPanel: View {
    @Environment(AwakeEngine.self) private var engine
    @Environment(Preferences.self) private var prefs
    @Environment(\.openSettings) private var openSettings
    @Environment(\.dismiss) private var dismiss

    private let quick: [Int] = [15, 30, 60, 120, 240]
    private let more: [Int] = [180, 360, 480, 720]

    var body: some View {
        @Bindable var prefs = prefs
        VStack(alignment: .leading, spacing: 14) {
            header

            Button {
                engine.toggle()
            } label: {
                Label(engine.isOn ? LocalizedStringKey("Turn off") : LocalizedStringKey("Keep my Mac awake"),
                      systemImage: engine.isOn ? "stop.fill" : "play.fill")
                    .font(.headline)
                    .frame(maxWidth: .infinity)
                    .padding(.vertical, 8)
            }
            .buttonStyle(.borderedProminent)
            .tint(engine.isOn ? Color.secondary : Theme.accent)
            .controlSize(.large)
            .keyboardShortcut(.defaultAction)

            VStack(alignment: .leading, spacing: 6) {
                Text("Keep awake for")
                    .font(.caption.weight(.semibold))
                    .foregroundStyle(.secondary)
                LazyVGrid(columns: Array(repeating: GridItem(.flexible(), spacing: 6), count: 3), spacing: 6) {
                    ForEach(quick, id: \.self) { minutes in
                        Button(DurationText.label(minutes: minutes)) { engine.start(for: TimeInterval(minutes * 60)) }
                    }
                    Button("End of day") { engine.startUntilEndOfDay() }
                }
                .buttonStyle(.bordered)
                .controlSize(.small)
                Menu("More durations") {
                    ForEach(more, id: \.self) { minutes in
                        Button(DurationText.label(minutes: minutes)) { engine.start(for: TimeInterval(minutes * 60)) }
                    }
                }
                .menuStyle(.borderlessButton)
                .controlSize(.small)
                .fixedSize()
            }

            Picker("Mode", selection: $prefs.mode) {
                Text("Invisible").tag(KeepAwakeMode.invisible)
                Text("Move mouse").tag(KeepAwakeMode.move)
            }
            .pickerStyle(.segmented)
            .labelsHidden()

            if engine.needsAccessibility {
                AccessibilityNotice(compact: true)
            }

            Divider()

            HStack {
                Button {
                    dismiss()
                    NSApp.activate(ignoringOtherApps: true)
                    openSettings()
                } label: {
                    Label("Settings…", systemImage: "gearshape")
                }
                .keyboardShortcut(",", modifiers: .command)
                Spacer()
                Button {
                    NSApp.terminate(nil)
                } label: {
                    Label("Quit", systemImage: "power")
                }
                .keyboardShortcut("q", modifiers: .command)
            }
            .buttonStyle(.borderless)
            .labelStyle(.titleAndIcon)
            .font(.callout)
            .foregroundStyle(.secondary)
        }
        .padding(16)
        .frame(width: 320)
        .onAppear { engine.refreshAccessibility() }
    }

    private var header: some View {
        HStack(spacing: 12) {
            ZStack {
                Circle().fill(statusColor.opacity(0.18))
                Image(systemName: prefs.menuBarSymbol.name(active: engine.isRunning))
                    .font(.system(size: 18, weight: .semibold))
                    .foregroundStyle(statusColor)
                    .symbolEffect(.pulse, isActive: engine.isRunning)
            }
            .frame(width: 40, height: 40)
            VStack(alignment: .leading, spacing: 2) {
                Text(verbatim: "Jigglr").font(.title3.weight(.semibold))
                Text(verbatim: engine.statusText)
                    .font(.callout)
                    .foregroundStyle(.secondary)
                    .contentTransition(.numericText())
            }
            Spacer()
            if let shortcut = prefs.hotkeyEnabled ? prefs.hotkey.displayString : nil {
                Text(verbatim: shortcut)
                    .font(.caption.monospaced())
                    .padding(.horizontal, 6).padding(.vertical, 3)
                    .background(.quaternary, in: RoundedRectangle(cornerRadius: 5))
                    .foregroundStyle(.secondary)
                    .help(Text("Keyboard shortcut"))
            }
        }
    }

    private var statusColor: Color {
        if engine.isRunning { return Theme.accent }
        if engine.isOn { return Theme.paused }
        return .secondary
    }
}

enum DurationText {
    /// "15 min", "1 uur", "2 u 30 min" — in de taal van het systeem.
    static func label(minutes: Int) -> String {
        Duration.seconds(minutes * 60).formatted(.units(allowed: [.hours, .minutes], width: .abbreviated))
    }
}

extension AwakeEngine {
    var statusText: String {
        guard isOn else { return String(localized: "Off, your Mac may sleep") }
        if let pauseReason { return pauseReason.text }
        if let endDate, let remaining {
            if remaining > 3600 * 3 || startedBySchedule {
                return String(localized: "Awake until \(endDate.formatted(date: .omitted, time: .shortened))")
            }
            return String(localized: "Awake for \(TimeText.short(remaining))")
        }
        return String(localized: "Awake until you stop")
    }
}

/// Uitleg + knoppen voor de Toegankelijkheid-toestemming.
struct AccessibilityNotice: View {
    var compact = false
    @Environment(AwakeEngine.self) private var engine

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            Label("Allow Accessibility to move the mouse", systemImage: "hand.raised.fill")
                .font(.callout.weight(.semibold))
                .foregroundStyle(Theme.paused)
            if !compact {
                Text("macOS only lets apps move the pointer after you allow it in System Settings › Privacy & Security › Accessibility. Until then Jigglr keeps your Mac awake invisibly.")
                    .font(.callout)
                    .foregroundStyle(.secondary)
                    .fixedSize(horizontal: false, vertical: true)
            }
            HStack {
                Button("Allow access") {
                    InputSimulator.requestAccess()
                    InputSimulator.openAccessibilitySettings()
                }
                Button("Check again") { engine.refreshAccessibility() }
                    .buttonStyle(.borderless)
            }
            .controlSize(.small)
        }
        .padding(10)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Theme.paused.opacity(0.1), in: RoundedRectangle(cornerRadius: 10))
    }
}
