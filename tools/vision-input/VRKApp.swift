import CompositorServices
import SwiftUI
import UnityFramework

@_silgen_name("VRKMenuCopy")
private func vrkMenuCopy(_ epoch: Int32, _ out: UnsafeMutablePointer<CChar>, _ capacity: Int32) -> Int32

// The Unity player owns the immersive space. Only publish changes to the
// window's presentation here; the window observes its own model separately.
@_silgen_name("VRKUIStatus") private func vrkStatus(_ output: UnsafeMutablePointer<Int32>) -> Int32
@_silgen_name("VRKUIVisible") private func vrkVisible(_ visible: Int32)
@_silgen_name("VRKUITouch") private func vrkTouch(_ epoch: Int32, _ hands: Int32)
@_silgen_name("VRKUICommand") private func vrkCommand(_ epoch: Int32, _ code: Int32, _ phase: Int32, _ amount: Float)

@MainActor
final class VRKPanelModel: ObservableObject {
    private(set) var scene = 0, page = 0, speed = 0, tracking = 0, heldHands = 0
    private(set) var loop = false, busy = false, alternate = false
    @Published private(set) var epoch: Int32 = 0
    private(set) var isMenu = false
    private(set) var menuTitle = ""
    private(set) var items = [VRKMenuItem]()
    var active: Bool { scene != 0 }
    private var previous = [Int32](repeating: 0, count: 5)

    func update() {
        var data = [Int32](repeating: 0, count: 5)
        let version = data.withUnsafeMutableBufferPointer { vrkStatus($0.baseAddress!) }
        guard version != epoch || previous != data else { return }
        let showMenu = data[3] & 8 != 0
        var parsed = [VRKMenuItem]()
        var title = ""
        if showMenu {
            var bytes = [CChar](repeating: 0, count: 32768)
            let n = bytes.withUnsafeMutableBufferPointer { vrkMenuCopy(version, $0.baseAddress!, Int32($0.count)) }
            guard n > 0 else { return }
            let rows = String(cString: bytes).split(separator: "\n", omittingEmptySubsequences: false)
            title = String(rows.first ?? "")
            for row in rows.dropFirst() {
                let fields = row.split(separator:"\t", maxSplits:2, omittingEmptySubsequences:false)
                guard fields.count == 3, let key = Int(fields[0]) else { continue }
                parsed.append(VRKMenuItem(id:key, label:String(fields[2]), enabled:fields[1] == "1"))
            }
            print("PC_MENU_WINDOW scene=\(data[0]) items=\(parsed.count)")
        }
        epoch = version
        menuTitle = title
        items = parsed
        isMenu = showMenu
        previous = data
        scene = Int(data[0])
        page = Int(data[1])
        speed = Int(data[2])
        busy = data[3] & 1 != 0
        loop = data[3] & 2 != 0
        alternate = data[3] & 4 != 0
        heldHands = Int((data[3] >> 4) & 3)
        tracking = Int(data[4])
    }
    func pressMenu(_ code: Int, token: Int32) {
        guard token == epoch && isMenu else { return }
        vrkCommand(token, Int32(code), 0, 0)
    }
    func press(_ code: Int) { if active { vrkCommand(epoch, Int32(code), 0, 0) } }
    func drag(_ phase: Int, _ amount: Float) { if active { vrkCommand(epoch, 9, Int32(phase), amount) } }
    func touch(_ mask: Int) { vrkTouch(epoch, Int32(mask)) }
}

@MainActor
final class VRKDisplay: ObservableObject {
    let controls = VRKPanelModel()
    @Published private(set) var requested = 0
    private var inactiveAt: TimeInterval?
    init() {
        Task { @MainActor [weak self] in
            while let current = self {
                current.refresh()
                try? await Task.sleep(nanoseconds: current.controls.active ? 60_000_000 : 200_000_000)
            }
        }
    }
    private func refresh() {
        controls.update()
        if controls.active {
            inactiveAt = nil
            let kind = controls.isMenu ? 2 : 1
            if requested != kind { requested = kind }
        } else if requested != 0 {
            let now = ProcessInfo.processInfo.systemUptime
            if let start = inactiveAt {
                if now - start > 1.5 { requested = 0 }
            } else { inactiveAt = now }
        }
    }
}

@main
struct UnityMetalMain: App {
    @UIApplicationDelegateAdaptor var swiftUIdelegate: UnitySwiftUIAppDelegate
    @StateObject private var display = VRKDisplay()
    @Environment(\.openWindow) private var openWindow
    @Environment(\.dismissWindow) private var dismissWindow
    private let panelID = "VRK.controls"

    var body: some Scene {
        unityVisionOSCompositorSpace
            .onChange(of: display.requested, initial: true) { _, active in
                if active != 0 {
                    print("PC_SPATIAL_WINDOW requested=1")
                    openWindow(id: panelID, value: 1)
                }
                else if display.controls.epoch != 0 { dismissWindow(id: panelID) }
            }
        panelGroup
    }
    private var panelGroup: some Scene {
        WindowGroup(id: panelID, for: Int.self) { _ in
            VRKControls(model: display.controls)
                .onAppear { vrkVisible(1) }
                .onDisappear { vrkVisible(0) }
        }
        .defaultSize(width: 550, height: 162)
        .windowResizability(.contentSize)
    }
}


private struct VRKControls: View {
    @ObservedObject var model: VRKPanelModel
    var body: some View {
        Group {
            if model.isMenu {
                VRKMenu(model: model)
            } else {
                VRKPanel(model: model).id(model.epoch)
            }
        }
    }
}
