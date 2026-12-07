import AppKit
import Carbon.HIToolbox

/// Een toetscombinatie in Carbon-termen (keyCode + modifiers).
struct HotKeyCombo: Codable, Hashable {
    var keyCode: UInt32
    var carbonModifiers: UInt32
    var keyLabel: String

    /// ⌃⌥⌘J
    static let `default` = HotKeyCombo(keyCode: UInt32(kVK_ANSI_J),
                                       carbonModifiers: UInt32(controlKey | optionKey | cmdKey),
                                       keyLabel: "J")

    var displayString: String {
        var s = ""
        if carbonModifiers & UInt32(controlKey) != 0 { s += "⌃" }
        if carbonModifiers & UInt32(optionKey) != 0 { s += "⌥" }
        if carbonModifiers & UInt32(shiftKey) != 0 { s += "⇧" }
        if carbonModifiers & UInt32(cmdKey) != 0 { s += "⌘" }
        return s + keyLabel
    }

    /// Maakt een combinatie van een NSEvent; vereist minstens ⌘, ⌃ of ⌥.
    init?(event: NSEvent) {
        let flags = event.modifierFlags.intersection(.deviceIndependentFlagsMask)
        var mods: UInt32 = 0
        if flags.contains(.control) { mods |= UInt32(controlKey) }
        if flags.contains(.option) { mods |= UInt32(optionKey) }
        if flags.contains(.shift) { mods |= UInt32(shiftKey) }
        if flags.contains(.command) { mods |= UInt32(cmdKey) }
        guard mods & UInt32(controlKey | optionKey | cmdKey) != 0 else { return nil }
        let label = (event.charactersIgnoringModifiers ?? "").uppercased()
        guard !label.isEmpty else { return nil }
        self.init(keyCode: UInt32(event.keyCode), carbonModifiers: mods, keyLabel: label)
    }

    init(keyCode: UInt32, carbonModifiers: UInt32, keyLabel: String) {
        self.keyCode = keyCode
        self.carbonModifiers = carbonModifiers
        self.keyLabel = keyLabel
    }
}

/// Globale sneltoets via Carbon: werkt in de sandbox en vraagt geen toestemming.
@MainActor
final class HotKeyCenter {
    static let shared = HotKeyCenter()
    private var hotKeyRef: EventHotKeyRef?
    private var handlerRef: EventHandlerRef?
    /// Tijdens het opnemen van een nieuwe sneltoets staat de oude even uit.
    var isRecording = false { didSet { sync() } }

    func sync() {
        unregister()
        let prefs = Preferences.shared
        guard prefs.hotkeyEnabled, !isRecording else { return }
        installHandlerIfNeeded()
        let id = EventHotKeyID(signature: OSType(0x4A49_474C), id: 1) // 'JIGL'
        RegisterEventHotKey(prefs.hotkey.keyCode, prefs.hotkey.carbonModifiers, id,
                            GetApplicationEventTarget(), 0, &hotKeyRef)
    }

    private func unregister() {
        if let hotKeyRef { UnregisterEventHotKey(hotKeyRef) }
        hotKeyRef = nil
    }

    private func installHandlerIfNeeded() {
        guard handlerRef == nil else { return }
        var spec = EventTypeSpec(eventClass: OSType(kEventClassKeyboard), eventKind: UInt32(kEventHotKeyPressed))
        InstallEventHandler(GetApplicationEventTarget(), { _, _, _ in
            Task { @MainActor in AwakeEngine.shared.toggle() }
            return OSStatus(noErr)
        }, 1, &spec, nil, &handlerRef)
    }
}
