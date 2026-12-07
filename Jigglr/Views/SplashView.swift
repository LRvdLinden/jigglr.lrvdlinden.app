import SwiftUI

/// Korte geanimeerde opstart (±1 s): het icoon "piept" en verdwijnt.
struct SplashView: View {
    let onFinish: () -> Void
    @State private var appear = false
    @State private var ripple = false
    @State private var fade = false
    @Environment(\.accessibilityReduceMotion) private var reduceMotion

    var body: some View {
        ZStack {
            ForEach(0..<3) { i in
                Circle()
                    .stroke(Theme.accent.opacity(0.35), lineWidth: 3)
                    .frame(width: 110, height: 110)
                    .scaleEffect(ripple ? 1.6 + Double(i) * 0.35 : 0.8)
                    .opacity(ripple ? 0 : 0.8)
                    .animation(.easeOut(duration: 0.8).delay(Double(i) * 0.08), value: ripple)
            }
            Image(nsImage: NSApplication.shared.applicationIconImage)
                .resizable()
                .frame(width: 128, height: 128)
                .scaleEffect(appear ? 1 : 0.6)
                .rotationEffect(.degrees(appear ? 0 : -8))
        }
        .frame(width: 260, height: 260)
        .opacity(fade ? 0 : (appear ? 1 : 0))
        .task {
            if reduceMotion {
                appear = true
                try? await Task.sleep(for: .milliseconds(600))
            } else {
                withAnimation(.spring(response: 0.35, dampingFraction: 0.6)) { appear = true }
                ripple = true
                try? await Task.sleep(for: .milliseconds(750))
            }
            withAnimation(.easeIn(duration: 0.2)) { fade = true }
            try? await Task.sleep(for: .milliseconds(220))
            onFinish()
        }
        .accessibilityHidden(true)
    }
}
