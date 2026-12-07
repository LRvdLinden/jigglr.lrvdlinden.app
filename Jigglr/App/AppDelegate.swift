import AppKit
import SwiftUI

@MainActor
final class AppDelegate: NSObject, NSApplicationDelegate {
    static private(set) weak var shared: AppDelegate?
    private var welcomeWindow: NSWindow?
    private var splashWindow: NSWindow?

    override init() {
        super.init()
        AppDelegate.shared = self
    }

    func applicationDidFinishLaunching(_ notification: Notification) {
        _ = AwakeEngine.shared
        HotKeyCenter.shared.sync()
        ReviewPrompter.registerUse()
        showSplash { [weak self] in
            if !UserDefaults.standard.bool(forKey: "onboarding.done") { self?.showWelcome() }
        }
    }

    func applicationWillTerminate(_ notification: Notification) {
        AwakeEngine.shared.stop()
    }

    // MARK: Splash (kort, ±1 s)

    private func showSplash(then done: @escaping () -> Void) {
        let size = NSSize(width: 260, height: 260)
        let window = NSWindow(contentRect: NSRect(origin: .zero, size: size), styleMask: [.borderless],
                              backing: .buffered, defer: false)
        window.isOpaque = false
        window.backgroundColor = .clear
        window.hasShadow = false
        window.level = .floating
        window.ignoresMouseEvents = true
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: SplashView {
            window.orderOut(nil)
            self.splashWindow = nil
            done()
        })
        window.center()
        window.orderFrontRegardless()
        splashWindow = window
    }

    // MARK: Welkomstscherm

    func showWelcome() {
        if let welcomeWindow {
            welcomeWindow.makeKeyAndOrderFront(nil)
            NSApp.activate(ignoringOtherApps: true)
            return
        }
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 520, height: 560),
                              styleMask: [.titled, .closable, .fullSizeContentView],
                              backing: .buffered, defer: false)
        window.titlebarAppearsTransparent = true
        window.titleVisibility = .hidden
        window.isMovableByWindowBackground = true
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: WelcomeRoot { [weak self] in
            UserDefaults.standard.set(true, forKey: "onboarding.done")
            self?.welcomeWindow?.close()
            self?.welcomeWindow = nil
        })
        window.center()
        welcomeWindow = window
        window.makeKeyAndOrderFront(nil)
        NSApp.activate(ignoringOtherApps: true)
    }
}

private struct WelcomeRoot: View {
    @AppStorage("ui.appearance") private var appearance: AppearanceSetting = .system
    let onFinish: () -> Void

    var body: some View {
        WelcomeView(onFinish: onFinish)
            .environment(AwakeEngine.shared)
            .environment(Preferences.shared)
            .preferredColorScheme(appearance.colorScheme)
            .tint(Theme.accent)
    }
}
