import Foundation
import IOKit.ps

/// Leest de stroombron (adapter/batterij) en het batterijpercentage.
enum PowerInfo {
    struct State: Equatable {
        var onBattery = false
        var level: Int?
    }

    static func read() -> State {
        guard let blob = IOPSCopyPowerSourcesInfo()?.takeRetainedValue() else { return State() }
        var state = State()
        if let type = IOPSGetProvidingPowerSourceType(blob)?.takeUnretainedValue() as String? {
            state.onBattery = type == kIOPMBatteryPowerKey
        }
        if let list = IOPSCopyPowerSourcesList(blob)?.takeRetainedValue() as? [CFTypeRef] {
            for source in list {
                guard let desc = IOPSGetPowerSourceDescription(blob, source)?.takeUnretainedValue() as? [String: Any],
                      let current = desc[kIOPSCurrentCapacityKey] as? Int,
                      let max = desc[kIOPSMaxCapacityKey] as? Int, max > 0 else { continue }
                state.level = current * 100 / max
            }
        }
        return state
    }
}
