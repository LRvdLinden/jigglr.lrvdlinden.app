import AppKit
import ApplicationServices
import Carbon.HIToolbox
import CoreGraphics

/// Bootst muis-, scroll-, klik- en toetsinvoer na. Vraagt Toegankelijkheid-toestemming.
@MainActor
enum InputSimulator {
    nonisolated static var isTrusted: Bool { AXIsProcessTrusted() }

    /// Toont de systeemvraag voor Toegankelijkheid (alleen na een actie van de gebruiker).
    static func requestAccess() {
        let key = kAXTrustedCheckOptionPrompt.takeUnretainedValue() as String
        _ = AXIsProcessTrustedWithOptions([key: true] as CFDictionary)
    }

    static func openAccessibilitySettings() {
        NSWorkspace.shared.open(AppLinks.accessibilitySettings)
    }

    static var cursorLocation: CGPoint {
        CGEvent(source: nil)?.location ?? .zero
    }

    /// Seconden sinds de laatste echte invoer van de gebruiker.
    static var userIdleSeconds: TimeInterval {
        CGEventSource.secondsSinceLastEventType(.hidSystemState, eventType: CGEventType(rawValue: ~0)!)
    }

    /// Hele bureaublad in CG-coördinaten (oorsprong linksboven).
    static var desktopBounds: CGRect {
        var ids = [CGDirectDisplayID](repeating: 0, count: 16)
        var count: UInt32 = 0
        CGGetActiveDisplayList(16, &ids, &count)
        return ids.prefix(Int(count)).reduce(CGRect.null) { $0.union(CGDisplayBounds($1)) }
    }

    private static func clamp(_ p: CGPoint) -> CGPoint {
        let b = desktopBounds
        guard !b.isNull else { return p }
        return CGPoint(x: min(max(p.x, b.minX), b.maxX - 1), y: min(max(p.y, b.minY), b.maxY - 1))
    }

    static func move(to point: CGPoint) {
        let p = clamp(point)
        CGEvent(mouseEventSource: nil, mouseType: .mouseMoved, mouseCursorPosition: p, mouseButton: .left)?
            .post(tap: .cghidEventTap)
    }

    static func click(at point: CGPoint) {
        let p = clamp(point)
        CGEvent(mouseEventSource: nil, mouseType: .leftMouseDown, mouseCursorPosition: p, mouseButton: .left)?
            .post(tap: .cghidEventTap)
        CGEvent(mouseEventSource: nil, mouseType: .leftMouseUp, mouseCursorPosition: p, mouseButton: .left)?
            .post(tap: .cghidEventTap)
    }

    static func scroll(dx: Int32, dy: Int32) {
        CGEvent(scrollWheelEvent2Source: nil, units: .pixel, wheelCount: 2, wheel1: dy, wheel2: dx, wheel3: 0)?
            .post(tap: .cghidEventTap)
    }

    /// Een "stille" toetsaanslag: Shift in en uit, typt niets.
    static func silentKeyPress() {
        let src = CGEventSource(stateID: .hidSystemState)
        let down = CGEvent(keyboardEventSource: src, virtualKey: CGKeyCode(kVK_Shift), keyDown: true)
        down?.flags = .maskShift
        down?.post(tap: .cghidEventTap)
        let up = CGEvent(keyboardEventSource: src, virtualKey: CGKeyCode(kVK_Shift), keyDown: false)
        up?.flags = []
        up?.post(tap: .cghidEventTap)
    }
}
