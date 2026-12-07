import CoreGraphics
import Foundation

/// Speelt één "jiggle" af: beweging volgens patroon en bereik, plus optioneel scrollen, klikken en een stille toets.
@MainActor
enum MotionPlayer {
    static func play(prefs: Preferences) async {
        let start = InputSimulator.cursorLocation
        let natural = prefs.naturalVariation

        for point in path(from: start, pattern: prefs.pattern, range: prefs.range, natural: natural) {
            InputSimulator.move(to: point)
            await pause(natural ? Int.random(in: 10...28) : 16)
            // Stop direct als de gebruiker de muis zelf pakt (cursor staat ergens anders).
            let now = InputSimulator.cursorLocation
            if hypot(now.x - point.x, now.y - point.y) > 25 { return }
        }

        if prefs.scroll != .off {
            let dy: Int32 = prefs.scroll == .horizontal ? 0 : 1
            let dx: Int32 = prefs.scroll == .vertical ? 0 : 1
            InputSimulator.scroll(dx: dx, dy: dy)
            await pause(60)
            InputSimulator.scroll(dx: -dx, dy: -dy)
        }

        if prefs.clickEnabled {
            for click in prefs.clickPoints {
                let p = CGPoint(x: click.x + (natural ? .random(in: -2...2) : 0),
                                y: click.y + (natural ? .random(in: -2...2) : 0))
                InputSimulator.move(to: p)
                await pause(80)
                InputSimulator.click(at: p)
                await pause(natural ? Int.random(in: 120...300) : 150)
            }
        }

        if prefs.returnToStart || prefs.clickEnabled {
            InputSimulator.move(to: start)
        }

        if prefs.silentKeyPress { InputSimulator.silentKeyPress() }
    }

    private static func pause(_ ms: Int) async {
        try? await Task.sleep(for: .milliseconds(ms))
    }

    static func path(from s: CGPoint, pattern: MovePattern, range: MoveRange, natural: Bool) -> [CGPoint] {
        let bounds = InputSimulator.desktopBounds
        let d = range.distance ?? 300
        func j() -> Double { natural ? .random(in: -0.35...0.35) * min(d, 6) : 0 }

        switch pattern {
        case .nudge:
            let step = max(1, d / 2)
            return [CGPoint(x: s.x + step + j(), y: s.y + j()), s]
        case .circle:
            let r = max(2, d / 2)
            return (1...16).map { i in
                let a = Double(i) / 16 * 2 * .pi
                return CGPoint(x: s.x + r * sin(a) + j(), y: s.y - r + r * cos(a) + j())
            }
        case .zigzag:
            let w = max(2, d / 3)
            return (1...6).map { i in
                CGPoint(x: s.x + Double(i) * w / 2 + j(), y: s.y + (i.isMultiple(of: 2) ? 0 : w) + j())
            } + [s]
        case .wander:
            let target: CGPoint
            if range == .full, !bounds.isNull {
                target = CGPoint(x: .random(in: bounds.minX...bounds.maxX - 1),
                                 y: .random(in: bounds.minY...bounds.maxY - 1))
            } else {
                let a = Double.random(in: 0..<(2 * .pi))
                target = CGPoint(x: s.x + cos(a) * d, y: s.y + sin(a) * d)
            }
            // Vloeiende boog met een zijwaartse knik, zoals een hand.
            let bend = CGPoint(x: (s.y - target.y) * 0.2, y: (target.x - s.x) * 0.2)
            let steps = max(8, min(40, Int(hypot(target.x - s.x, target.y - s.y) / 12)))
            return (1...steps).map { i in
                let t = Double(i) / Double(steps)
                let e = t * t * (3 - 2 * t) // ease in-out
                let arc = sin(t * .pi)
                return CGPoint(x: s.x + (target.x - s.x) * e + bend.x * arc + j(),
                               y: s.y + (target.y - s.y) * e + bend.y * arc + j())
            }
        }
    }
}
