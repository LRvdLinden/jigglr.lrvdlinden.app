import SwiftUI

/// Welkomstscherm bij de eerste start: 2 pagina's.
struct WelcomeView: View {
    let onFinish: () -> Void
    @Environment(AwakeEngine.self) private var engine
    @Environment(Preferences.self) private var prefs
    @State private var page = 0

    var body: some View {
        VStack(spacing: 0) {
            Group {
                if page == 0 { intro } else { modes }
            }
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .transition(.asymmetric(insertion: .move(edge: .trailing).combined(with: .opacity),
                                    removal: .move(edge: .leading).combined(with: .opacity)))

            HStack {
                HStack(spacing: 6) {
                    ForEach(0..<2) { i in
                        Circle().fill(i == page ? Theme.accent : Color.secondary.opacity(0.3)).frame(width: 7, height: 7)
                    }
                }
                .accessibilityHidden(true)
                Spacer()
                if page == 1 {
                    Button("Back") { withAnimation { page = 0 } }
                        .buttonStyle(.borderless)
                }
                Button(page == 0 ? LocalizedStringKey("Continue") : LocalizedStringKey("Start using Jigglr")) {
                    if page == 0 { withAnimation { page = 1 } } else { onFinish() }
                }
                .buttonStyle(.borderedProminent)
                .controlSize(.large)
                .keyboardShortcut(.defaultAction)
            }
            .padding(24)
        }
        .frame(width: 520, height: 560)
        .background(
            LinearGradient(colors: [Theme.accentSoft, Color(nsColor: .windowBackgroundColor)],
                           startPoint: .top, endPoint: .center)
        )
    }

    private var intro: some View {
        VStack(spacing: 18) {
            Image(nsImage: NSApplication.shared.applicationIconImage)
                .resizable().frame(width: 112, height: 112)
                .accessibilityHidden(true)
            Text("Welcome to Jigglr")
                .font(.largeTitle.weight(.bold))
            Text("Jigglr keeps your Mac awake and your status active, right from the menu bar.")
                .font(.title3)
                .foregroundStyle(.secondary)
                .multilineTextAlignment(.center)
                .frame(maxWidth: 400)
            VStack(alignment: .leading, spacing: 14) {
                FeatureRow(symbol: "menubar.arrow.up.rectangle", title: "Lives in your menu bar",
                           text: "Click the pointer icon at the top of your screen to start or stop.")
                FeatureRow(symbol: "timer", title: "Timers and schedules",
                           text: "Stay awake for a while, until a set time or during your work hours.")
                FeatureRow(symbol: "keyboard", title: "Keyboard shortcut",
                           text: "Toggle Jigglr anywhere with ⌃⌥⌘J.")
            }
            .frame(maxWidth: 400)
            .padding(.top, 6)
        }
        .padding(.horizontal, 32)
    }

    private var modes: some View {
        @Bindable var prefs = prefs
        return VStack(spacing: 18) {
            Image(systemName: "cursorarrow.rays")
                .font(.system(size: 54, weight: .semibold))
                .foregroundStyle(Theme.accent)
                .symbolEffect(.pulse)
                .accessibilityHidden(true)
            Text("How should Jigglr keep you awake?")
                .font(.title.weight(.bold))
                .multilineTextAlignment(.center)
            VStack(spacing: 10) {
                ModeCard(selected: prefs.mode == .invisible, symbol: "eye.slash",
                         title: "Invisible",
                         text: "Prevents sleep without touching your pointer. No permission needed.") {
                    prefs.mode = .invisible
                }
                ModeCard(selected: prefs.mode == .move, symbol: "cursorarrow.motionlines",
                         title: "Move mouse",
                         text: "Also moves the pointer a tiny bit so apps keep you shown as active.") {
                    prefs.mode = .move
                }
            }
            .frame(maxWidth: 420)
            if prefs.mode == .move, !engine.accessibilityGranted {
                AccessibilityNotice()
                    .frame(maxWidth: 420)
            }
        }
        .padding(.horizontal, 32)
    }
}

private struct FeatureRow: View {
    let symbol: String
    let title: LocalizedStringKey
    let text: LocalizedStringKey

    var body: some View {
        HStack(alignment: .top, spacing: 14) {
            Image(systemName: symbol)
                .font(.title2)
                .foregroundStyle(Theme.accent)
                .frame(width: 32)
                .accessibilityHidden(true)
            VStack(alignment: .leading, spacing: 2) {
                Text(title).font(.headline)
                Text(text).foregroundStyle(.secondary).fixedSize(horizontal: false, vertical: true)
            }
        }
    }
}

private struct ModeCard: View {
    let selected: Bool
    let symbol: String
    let title: LocalizedStringKey
    let text: LocalizedStringKey
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 14) {
                Image(systemName: symbol)
                    .font(.title2)
                    .foregroundStyle(selected ? Theme.accent : .secondary)
                    .frame(width: 32)
                VStack(alignment: .leading, spacing: 2) {
                    Text(title).font(.headline)
                    Text(text).font(.callout).foregroundStyle(.secondary)
                        .fixedSize(horizontal: false, vertical: true)
                }
                Spacer()
                Image(systemName: selected ? "checkmark.circle.fill" : "circle")
                    .font(.title3)
                    .foregroundStyle(selected ? Theme.accent : .secondary)
            }
            .padding(14)
            .background(selected ? Theme.accentSoft : Color.secondary.opacity(0.06),
                        in: RoundedRectangle(cornerRadius: 14, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 14, style: .continuous)
                .strokeBorder(selected ? Theme.accent : .clear, lineWidth: 1.5))
            .contentShape(RoundedRectangle(cornerRadius: 14, style: .continuous))
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}
