import AppKit
import SwiftUI
import UniformTypeIdentifiers

/// Lijst met klikposities; een nieuwe positie leg je vast door de cursor ergens neer te zetten.
struct ClickPointsEditor: View {
    @Environment(Preferences.self) private var prefs
    @State private var countdown: Int?

    var body: some View {
        ForEach(prefs.clickPoints) { point in
            HStack {
                Image(systemName: "cursorarrow.click").foregroundStyle(Theme.accent)
                Text(verbatim: "x \(Int(point.x)), y \(Int(point.y))").monospacedDigit()
                Spacer()
                Button {
                    prefs.clickPoints.removeAll { $0.id == point.id }
                } label: {
                    Image(systemName: "minus.circle.fill").foregroundStyle(.secondary)
                }
                .buttonStyle(.borderless)
                .accessibilityLabel(Text("Remove"))
            }
        }
        HStack {
            Button {
                capture()
            } label: {
                if let countdown {
                    Text("Place the pointer… \(countdown)")
                } else {
                    Label("Add position", systemImage: "plus")
                }
            }
            .disabled(countdown != nil)
            Spacer()
            Text("You get 3 seconds to place the pointer.")
                .font(.caption).foregroundStyle(.secondary)
        }
    }

    private func capture() {
        Task { @MainActor in
            for n in stride(from: 3, through: 1, by: -1) {
                countdown = n
                try? await Task.sleep(for: .seconds(1))
            }
            countdown = nil
            let p = InputSimulator.cursorLocation
            prefs.clickPoints.append(ClickPoint(x: p.x, y: p.y))
            NSSound.beep()
        }
    }
}

/// Kies apps uit wat er draait of uit de map Programma's.
struct AppListEditor: View {
    @Binding var apps: [AppRef]

    var body: some View {
        ForEach(apps) { app in
            HStack {
                AppIconView(bundleID: app.bundleID)
                Text(verbatim: app.name)
                Spacer()
                Button {
                    apps.removeAll { $0.id == app.id }
                } label: {
                    Image(systemName: "minus.circle.fill").foregroundStyle(.secondary)
                }
                .buttonStyle(.borderless)
                .accessibilityLabel(Text("Remove"))
            }
        }
        HStack {
            Menu {
                ForEach(runningApps) { app in
                    Button(app.name) { add(app) }
                }
            } label: {
                Label("Add running app", systemImage: "plus")
            }
            .fixedSize()
            Button("Choose…") { choose() }
        }
    }

    private var runningApps: [AppRef] {
        NSWorkspace.shared.runningApplications
            .filter { $0.activationPolicy == .regular && $0.bundleIdentifier != Bundle.main.bundleIdentifier }
            .compactMap { app in
                guard let id = app.bundleIdentifier else { return nil }
                return AppRef(bundleID: id, name: app.localizedName ?? id)
            }
            .filter { ref in !apps.contains(where: { $0.bundleID == ref.bundleID }) }
            .sorted { $0.name.localizedCaseInsensitiveCompare($1.name) == .orderedAscending }
    }

    private func add(_ app: AppRef) {
        guard !apps.contains(where: { $0.bundleID == app.bundleID }) else { return }
        apps.append(app)
    }

    private func choose() {
        let panel = NSOpenPanel()
        panel.allowedContentTypes = [.application]
        panel.directoryURL = URL(fileURLWithPath: "/Applications")
        panel.allowsMultipleSelection = true
        guard panel.runModal() == .OK else { return }
        for url in panel.urls {
            guard let bundle = Bundle(url: url), let id = bundle.bundleIdentifier else { continue }
            let name = FileManager.default.displayName(atPath: url.path).replacingOccurrences(of: ".app", with: "")
            add(AppRef(bundleID: id, name: name))
        }
    }
}

private struct AppIconView: View {
    let bundleID: String
    var body: some View {
        if let url = NSWorkspace.shared.urlForApplication(withBundleIdentifier: bundleID) {
            Image(nsImage: NSWorkspace.shared.icon(forFile: url.path))
                .resizable().frame(width: 20, height: 20)
        } else {
            Image(systemName: "app.dashed").frame(width: 20, height: 20)
        }
    }
}

/// Neemt een nieuwe sneltoets op.
struct HotKeyRecorder: View {
    @Binding var combo: HotKeyCombo
    @State private var recording = false
    @State private var monitor: Any?

    var body: some View {
        HStack(spacing: 8) {
            Button {
                recording ? stop() : start()
            } label: {
                Group {
                    if recording {
                        Text("Press keys…")
                    } else {
                        Text(verbatim: combo.displayString).monospaced()
                    }
                }
                .frame(minWidth: 90)
            }
            if combo != .default, !recording {
                Button {
                    combo = .default
                } label: {
                    Image(systemName: "arrow.uturn.backward")
                }
                .buttonStyle(.borderless)
                .help(Text("Reset to ⌃⌥⌘J"))
                .accessibilityLabel(Text("Reset to ⌃⌥⌘J"))
            }
        }
        .onDisappear { stop() }
    }

    private func start() {
        recording = true
        HotKeyCenter.shared.isRecording = true
        monitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { event in
            if event.keyCode == 53 { // Esc
                stop(); return nil
            }
            if let new = HotKeyCombo(event: event) {
                combo = new
                stop()
                return nil
            }
            return event
        }
    }

    private func stop() {
        if let monitor { NSEvent.removeMonitor(monitor) }
        monitor = nil
        recording = false
        HotKeyCenter.shared.isRecording = false
    }
}

struct WhatsNewView: View {
    @Environment(\.dismiss) private var dismiss

    var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            HStack {
                Image(systemName: "sparkles").font(.title).foregroundStyle(Theme.accent)
                Text("What's new in Jigglr").font(.title2.weight(.bold))
            }
            VStack(alignment: .leading, spacing: 10) {
                Label("The first version of Jigglr.", systemImage: "1.circle")
                Label("Invisible and Move mouse modes.", systemImage: "cursorarrow.rays")
                Label("Timers, daily stop time and schedules.", systemImage: "calendar.badge.clock")
                Label("Smart pauses for battery, lock screen and apps.", systemImage: "pause.circle")
                Label("Keyboard shortcut and Shortcuts actions.", systemImage: "keyboard")
            }
            HStack {
                Spacer()
                Button("Done") { dismiss() }
                    .keyboardShortcut(.defaultAction)
            }
        }
        .padding(24)
        .frame(width: 420)
    }
}
