import SwiftUI

struct VRKPanel: View {
    @ObservedObject var model: VRKPanelModel
    @GestureState private var pinchMask = 0
    @GestureState private var dragging = false
    @State private var dragOpen = false
    @State private var lastDrag: Float = 0

    private var directional: Bool { model.scene == 18 || model.scene == 19 }
    private var actionLabel: String {
        if directional { return model.loop ? "停止" : "开始" }
        return model.loop ? "主操作" : "开始"
    }

    private var trackingLabel: String {
        if !model.active { return "正在切换场景" }
        if model.busy { return "请稍候" }
        #if targetEnvironment(simulator)
        return "模拟器 · 点按选择"
        #else
        switch model.heldHands {
        case 3: return "双手接触中"
        case 2: return "右手接触中"
        case 1: return "左手接触中"
        default: break
        }
        switch model.tracking {
        case 3: return "双手追踪中"
        case 2: return "右手追踪中"
        case 1: return "左手追踪中"
        case 0: return "看向按钮，轻捏选择"
        case -1: return "请允许手部追踪"
        case -2: return "近距离追踪未授权"
        default: return "近距离追踪不可用"
        }
        #endif
    }

    private func icon(_ symbol: String, _ title: String, _ code: Int) -> some View {
        Button { model.press(code) } label: {
            Image(systemName: symbol).frame(width: 30, height: 34)
        }
        .buttonBorderShape(.circle)
        .accessibilityLabel(Text(title))
    }

    private var controls: some View {
        HStack(spacing: 10) {
            if directional {
                icon("arrow.left", "向左", 6)
            }
            Button { model.press(1) } label: {
                Text(actionLabel).frame(minWidth: 40)
            }
            .buttonStyle(.borderedProminent)
            .disabled(model.busy)
            if directional {
                icon("arrow.right", "向右", 0)
            } else {
                Button(model.alternate ? "恢复" : "切换") { model.press(0) }
                    .accessibilityLabel(model.alternate ? "恢复动作" : "切换动作")
                Button("辅助") { model.press(2) }
                    .accessibilityLabel("辅助操作")
            }
            if model.scene != 18 {
                icon("minus", "减慢", 4)
                VStack(spacing: 1) {
                    Text("\(model.speed)%").monospacedDigit().fontWeight(.semibold)
                    Text("上下拖动").font(.caption2).foregroundStyle(.secondary)
                }
                .frame(width: 84, height: 56)
                .background(.thinMaterial, in: Capsule())
                .contentShape(Capsule())
                .hoverEffect(.highlight)
                .accessibilityElement(children: .ignore)
                .accessibilityLabel("速度")
                .accessibilityValue("\(model.speed)%")
                .accessibilityAdjustableAction { dir in
                    switch dir {
                    case .increment: model.press(3)
                    case .decrement: model.press(4)
                    @unknown default: break
                    }
                }
                .gesture(speedGesture)
                icon("plus", "加快", 3)
            }
        }
    }

    private var speedGesture: some Gesture {
        DragGesture(minimumDistance: 2, coordinateSpace: .global)
            .updating($dragging) { _, state, _ in state = true }
            .onChanged { sample in
                guard model.active else { return }
                if !dragOpen {
                    dragOpen = true
                    model.drag(1, 0)
                }
                lastDrag = Float(-sample.translation.height / 120)
                model.drag(2, lastDrag)
            }
            .onEnded { sample in
                guard dragOpen else { return }
                dragOpen = false
                model.drag(3, Float(-sample.translation.height / 120))
            }
    }

    // Observe only pinches that belong to the panel. Older runtimes cannot
    // disambiguate the initiating hand, so suppress both until it releases.
    private var panelPinches: some Gesture {
        SpatialEventGesture().updating($pinchMask) { events, state, _ in
            var mask = 0
            for event in events where event.phase == .active {
                guard event.kind == .directPinch || event.kind == .indirectPinch else { continue }
                if #available(visionOS 2.0, *), let hand = event.chirality {
                    mask |= hand == .left ? 1 : 2
                } else {
                    mask |= 3
                }
            }
            state = mask
        }
    }

    private func cancelInput() {
        model.touch(0)
        if dragOpen {
            dragOpen = false
            model.drag(4, lastDrag)
        }
    }

    var body: some View {
        VStack(spacing: 8) {
            HStack(spacing: 10) {
                if model.page > 0 {
                    icon("chevron.left", "上一组", 7)
                    Text("\(model.page) / 8").monospacedDigit().fontWeight(.medium)
                    icon("chevron.right", "下一组", 8)
                }
                Spacer(minLength: 0)
                Text(trackingLabel).font(.subheadline).foregroundStyle(.secondary)
                Spacer(minLength: 0)
                Button("退出") { model.press(5) }
            }
            Divider()
            controls
        }
        .lineLimit(1)
        .minimumScaleFactor(0.82)
        .controlSize(.regular)
        .padding(.horizontal, 18)
        .frame(width: 550, height: 162)
        .disabled(!model.active)
        .simultaneousGesture(panelPinches)
        .onChange(of: pinchMask) { _, mask in model.touch(model.active ? mask : 0) }
        .onChange(of: dragging) { _, active in
            // @GestureState also resets if the system cancels without onEnded.
            if !active && dragOpen {
                dragOpen = false
                model.drag(4, lastDrag)
            }
        }
        .onChange(of: model.active) { _, active in if !active { cancelInput() } }
        .onDisappear { cancelInput() }
    }
}
