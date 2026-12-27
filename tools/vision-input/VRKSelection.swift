import SwiftUI
// System indirect pinches for the in-world controls if the native window is
// closed. The selection ray exists only with a spatial event, never at rest.
@_silgen_name("VRKUIRay")
private func vrkRay(_ id: Int32, _ phase: Int32, _ hands: Int32,
                    _ ox: Float, _ oy: Float, _ oz: Float, _ dx: Float, _ dy: Float, _ dz: Float, _ y: Float)

private var vrkActive: [SpatialEventCollection.Event.ID: Int32] = [:]
private var vrkNext: Int32 = 1
private func vrkSelection(_ events: SpatialEventCollection) {
    for event in events {
        let old = vrkActive[event.id]
        guard old != nil || event.kind == .indirectPinch || event.kind == .directPinch else { continue }
        var side: Int32 = 3
        if #available(visionOS 2.0, *), let hand = event.chirality {
            side = hand == .left ? 1 : 2
        }
        switch event.phase {
        case .active:
            if old == nil {
                guard event.selectionRay != nil else { continue }
                vrkNext = vrkNext % 1000000 + 1
                vrkActive[event.id] = vrkNext
            }
            let origin = event.selectionRay?.origin.vector ?? .zero
            let dir = event.selectionRay?.direction.vector ?? .zero
            let y = event.inputDevicePose?.pose3D.position.vector.y ?? -1000
            vrkRay(old ?? vrkNext, old == nil ? 1 : 2, side, Float(origin.x), Float(origin.y),
                   -Float(origin.z), Float(dir.x), Float(dir.y), -Float(dir.z), Float(y))
        case .ended, .cancelled:
            if let id = vrkActive.removeValue(forKey: event.id) {
                vrkRay(id, event.phase == .ended ? 3 : 4, side, 0, 0, 0, 0, 0, 0, -1000)
            }
        @unknown default: break
        }
    }
    for (key,id) in vrkActive where !events.contains(where: { $0.id == key }) {
        vrkActive.removeValue(forKey: key)
        vrkRay(id,4,3,0,0,0,0,0,0,-1000)
    }
}
