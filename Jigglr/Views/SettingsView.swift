import SwiftUI

struct SettingsView: View {
    var body: some View {
        TabView {
            AwakeSettings()
                .tabItem { Label("Keep awake", systemImage: "cursorarrow.rays") }
            MovementSettings()
                .tabItem { Label("Movement", systemImage: "cursorarrow.motionlines") }
            ScheduleSettings()
                .tabItem { Label("Schedule", systemImage: "calendar.badge.clock") }
            ConditionSettings()
                .tabItem { Label("Conditions", systemImage: "switch.2") }
            GeneralSettings()
                .tabItem { Label("General", systemImage: "gearshape") }
        }
        .frame(width: 560, height: 620)
    }
}

// MARK: - Wakker houden

private struct AwakeSettings: View {
    @Environment(AwakeEngine.self) private var engine
    @Environment(Preferences.self) private var prefs

    var body: some View {
        @Bindable var prefs = prefs
        Form {
            Section {
                Picker("Mode", selection: $prefs.mode) {
                    Text("Invisible: only prevent sleep").tag(KeepAwakeMode.invisible)
                    Text("Move mouse: also simulate activity").tag(KeepAwakeMode.move)
                }
                .pickerStyle(.radioGroup)
                if engine.needsAccessibility { AccessibilityNotice() }
            } footer: {
                Text("Invisible mode works without any permission. Move mouse keeps chat and video apps showing you as active.")
            }

            Section {
                Toggle("Keep the display on", isOn: $prefs.keepDisplayOn)
                Toggle("Turn on when Jigglr starts", isOn: $prefs.activateOnLaunch)
            } footer: {
                Text("When the display may sleep, your Mac itself still stays awake, so downloads and calls keep running.")
            }

            Section("Stop automatically") {
                Toggle("Every day at", isOn: $prefs.stopAtTimeEnabled)
                if prefs.stopAtTimeEnabled {
                    DatePicker("Time", selection: MinutesBinding.date($prefs.stopAtMinutes),
                               displayedComponents: .hourAndMinute)
                }
                LabeledContent("Timer") {
                    Menu("Start with a timer") {
                        ForEach([15, 30, 45, 60, 90, 120, 180, 240, 360, 480, 600, 720], id: \.self) { m in
                            Button(DurationText.label(minutes: m)) { engine.start(for: TimeInterval(m * 60)) }
                        }
                    }
                    .fixedSize()
                }
            }
        }
        .formStyle(.grouped)
    }
}

// MARK: - Beweging

private struct MovementSettings: View {
    @Environment(AwakeEngine.self) private var engine
    @Environment(Preferences.self) private var prefs
    private let intervals = [5, 10, 15, 30, 45, 60, 90, 120, 180, 300, 600]

    var body: some View {
        @Bindable var prefs = prefs
        Form {
            if prefs.mode != .move {
                Section {
                    Label("These settings are used in Move mouse mode.", systemImage: "info.circle")
                        .foregroundStyle(.secondary)
                    Button("Switch to Move mouse") { prefs.mode = .move }
                }
            } else if engine.needsAccessibility {
                Section { AccessibilityNotice() }
            }

            Section("Rhythm") {
                Picker("Every", selection: $prefs.moveInterval) {
                    ForEach(intervals, id: \.self) { s in
                        Text(verbatim: Duration.seconds(s).formatted(.units(allowed: [.minutes, .seconds], width: .abbreviated))).tag(s)
                    }
                }
                Picker("Start delay", selection: $prefs.startDelay) {
                    Text("None").tag(0)
                    ForEach([10, 30, 60, 120, 300], id: \.self) { s in
                        Text(verbatim: Duration.seconds(s).formatted(.units(allowed: [.minutes, .seconds], width: .abbreviated))).tag(s)
                    }
                }
                Toggle("Only when I'm not using the Mac", isOn: $prefs.onlyWhenIdle)
                Toggle("Natural variation", isOn: $prefs.naturalVariation)
            }

            Section("Movement") {
                Picker("Pattern", selection: $prefs.pattern) {
                    Text("Nudge").tag(MovePattern.nudge)
                    Text("Circle").tag(MovePattern.circle)
                    Text("Zigzag").tag(MovePattern.zigzag)
                    Text("Wander").tag(MovePattern.wander)
                }
                Picker("Range", selection: $prefs.range) {
                    Text("Small, a few pixels").tag(MoveRange.small)
                    Text("Medium, nearby").tag(MoveRange.medium)
                    Text("Full screen").tag(MoveRange.full)
                }
                Toggle("Return the pointer to where it was", isOn: $prefs.returnToStart)
            }

            Section {
                Picker("Scroll", selection: $prefs.scroll) {
                    Text("Off").tag(ScrollDirection.off)
                    Text("Vertical").tag(ScrollDirection.vertical)
                    Text("Horizontal").tag(ScrollDirection.horizontal)
                    Text("Both").tag(ScrollDirection.both)
                }
                Toggle("Silent key press", isOn: $prefs.silentKeyPress)
            } header: {
                Text("Extra activity")
            } footer: {
                Text("Scrolling moves one pixel and back. The silent key press taps Shift, which types nothing, for tools that also watch the keyboard.")
            }

            Section {
                Toggle("Click at chosen positions", isOn: $prefs.clickEnabled)
                if prefs.clickEnabled { ClickPointsEditor() }
            } header: {
                Text("Clicks")
            } footer: {
                Text("Pick an empty spot, like your desktop or a window title, so a click never changes anything.")
            }
        }
        .formStyle(.grouped)
    }
}

// MARK: - Planning

private struct ScheduleSettings: View {
    @Environment(Preferences.self) private var prefs

    var body: some View {
        @Bindable var prefs = prefs
        Form {
            Section {
                Toggle("Turn on automatically", isOn: $prefs.scheduleEnabled)
            } footer: {
                Text("Jigglr turns itself on and off at these times. If you switch it off yourself, it waits for the next scheduled time.")
            }
            Section("Days and hours") {
                WeekdayPicker(selection: $prefs.scheduleDays)
                DatePicker("From", selection: MinutesBinding.date($prefs.scheduleStart), displayedComponents: .hourAndMinute)
                DatePicker("Until", selection: MinutesBinding.date($prefs.scheduleEnd), displayedComponents: .hourAndMinute)
                if prefs.scheduleEnd <= prefs.scheduleStart {
                    Label("The end time must be later than the start time.", systemImage: "exclamationmark.triangle")
                        .foregroundStyle(Theme.paused)
                }
            }
            .disabled(!prefs.scheduleEnabled)
            Section {
                Toggle("Natural times", isOn: $prefs.scheduleRandomOffset)
            } footer: {
                Text("Shifts the start, end and daily stop time by a random 1 to 5 minutes each day.")
            }
        }
        .formStyle(.grouped)
    }
}

// MARK: - Voorwaarden

private struct ConditionSettings: View {
    @Environment(Preferences.self) private var prefs

    var body: some View {
        @Bindable var prefs = prefs
        Form {
            Section("Battery") {
                Toggle("Pause on battery power", isOn: $prefs.pauseOnBattery)
                Toggle("Pause when the battery is low", isOn: $prefs.pauseOnLowBattery)
                    .disabled(prefs.pauseOnBattery)
                if prefs.pauseOnLowBattery, !prefs.pauseOnBattery {
                    Stepper(value: $prefs.lowBatteryThreshold, in: 5...90, step: 5) {
                        Text("Below \(prefs.lowBatteryThreshold)%")
                    }
                }
            }
            Section("Screen") {
                Toggle("Pause when the screen is locked", isOn: $prefs.pauseWhenLocked)
                Toggle("Only with an external display", isOn: $prefs.onlyWithExternalDisplay)
            }
            Section {
                AppListEditor(apps: $prefs.onlyWhileAppsRunning)
            } header: {
                Text("Only while one of these apps is open")
            } footer: {
                Text("Leave empty to work with every app.")
            }
            Section {
                AppListEditor(apps: $prefs.pauseWhenAppsFrontmost)
            } header: {
                Text("Pause while one of these apps is in front")
            } footer: {
                Text("Useful for games, presentations or video calls.")
            }
        }
        .formStyle(.grouped)
    }
}

// MARK: - Algemeen (+ Weergave, links, Ontdekken, footer)

private struct GeneralSettings: View {
    @Environment(Preferences.self) private var prefs
    @AppStorage("ui.appearance") private var appearance: AppearanceSetting = .system
    @State private var launchAtLogin = LaunchAtLogin.isEnabled
    @State private var showWhatsNew = false

    var body: some View {
        @Bindable var prefs = prefs
        Form {
            Section("General") {
                Toggle("Open at login", isOn: $launchAtLogin)
                    .onChange(of: launchAtLogin) { _, on in
                        LaunchAtLogin.set(on)
                        launchAtLogin = LaunchAtLogin.isEnabled
                    }
                Toggle("Keyboard shortcut", isOn: $prefs.hotkeyEnabled)
                if prefs.hotkeyEnabled {
                    LabeledContent("Shortcut") { HotKeyRecorder(combo: $prefs.hotkey) }
                }
            }

            Section("Menu bar") {
                Picker("Icon", selection: $prefs.menuBarSymbol) {
                    ForEach(MenuBarSymbol.allCases) { symbol in
                        Image(systemName: symbol.name(active: true)).tag(symbol)
                    }
                }
                .pickerStyle(.segmented)
                Toggle("Show remaining time", isOn: $prefs.showTimeInMenuBar)
            }

            Section("Appearance") {
                Picker("Appearance", selection: $appearance) {
                    ForEach(AppearanceSetting.allCases) { Text($0.label).tag($0) }
                }
            }

            Section {
                Link(destination: AppLinks.privacy) { Label("Privacy policy", systemImage: "hand.raised") }
                Link(destination: AppLinks.support) { Label("Support", systemImage: "questionmark.circle") }
                Button { showWhatsNew = true } label: { Label("What's new", systemImage: "sparkles") }
                Link(destination: AppLinks.donate) { Label("Support the developer", systemImage: "heart") }
                Button { AppDelegate.shared?.showWelcome() } label: {
                    Label("Show the welcome screen", systemImage: "hand.wave")
                }
            }
            .buttonStyle(.link)

            Section(MoreAppsText.current.section) {
                MoreAppsCard()
                    .listRowInsets(EdgeInsets())
                    .listRowBackground(Color.clear)
            }

            Section {
                AppInfoFooter()
                    .listRowInsets(EdgeInsets())
                    .listRowBackground(Color.clear)
            }
        }
        .formStyle(.grouped)
        .sheet(isPresented: $showWhatsNew) { WhatsNewView() }
        .onAppear { launchAtLogin = LaunchAtLogin.isEnabled }
    }
}

// MARK: - Hulpjes

enum MinutesBinding {
    /// Koppelt "minuten na middernacht" aan een DatePicker.
    static func date(_ minutes: Binding<Int>) -> Binding<Date> {
        Binding {
            Calendar.current.startOfDay(for: .now).addingTimeInterval(TimeInterval(minutes.wrappedValue * 60))
        } set: { date in
            let c = Calendar.current.dateComponents([.hour, .minute], from: date)
            minutes.wrappedValue = (c.hour ?? 0) * 60 + (c.minute ?? 0)
        }
    }
}

struct WeekdayPicker: View {
    @Binding var selection: Set<Int>

    var body: some View {
        let cal = Calendar.current
        let symbols = cal.shortStandaloneWeekdaySymbols
        let order = (0..<7).map { (cal.firstWeekday - 1 + $0) % 7 + 1 }
        LabeledContent("Days") {
            HStack(spacing: 4) {
                ForEach(order, id: \.self) { day in
                    let on = selection.contains(day)
                    Button {
                        if on { selection.remove(day) } else { selection.insert(day) }
                    } label: {
                        Text(verbatim: symbols[day - 1].prefix(2).capitalized)
                            .font(.callout.weight(.medium))
                            .frame(width: 34, height: 26)
                            .background(on ? Theme.accent : Color.secondary.opacity(0.12),
                                        in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                            .foregroundStyle(on ? Color.white : Color.primary)
                    }
                    .buttonStyle(.plain)
                    .accessibilityLabel(Text(verbatim: cal.standaloneWeekdaySymbols[day - 1]))
                    .accessibilityAddTraits(on ? .isSelected : [])
                }
            }
        }
    }
}
