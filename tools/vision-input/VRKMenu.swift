import SwiftUI

struct VRKMenuItem: Identifiable {
    let id: Int
    let label: String
    let enabled: Bool
}

struct VRKMenu: View {
    @ObservedObject var model: VRKPanelModel
    @State private var collapsed = false

    private var symbol: String {
        switch model.scene {
        case 7: return "gamecontroller"
        case 11: return "tshirt"
        case 12: return "book"
        case 13: return "map"
        case 14: return "hand.tap"
        case 26: return "photo.on.rectangle"
        default: return "square.grid.2x2"
        }
    }

    // Reserve two text columns for wide glyphs and space for a disabled icon.
    private var labelWidth: Int {
        model.items.map { item in
            item.label.reduce(item.enabled ? 0 : 3) { $0 + ($1.isASCII ? 1 : 2) }
        }.max() ?? 0
    }
    private var columns: Int {
        if labelWidth > 34 { return 1 }
        if model.scene == 7 { return 2 }
        if labelWidth <= 12 && (model.items.count == 3 || model.items.count >= 9) { return 3 }
        return 2
    }
    private var rows: Int { (model.items.count + columns - 1) / columns }

    private var foldButton: some View {
        Button { collapsed.toggle() } label: {
            Image(systemName: collapsed ? "square.grid.2x2" : "chevron.down")
                .frame(width: 32, height: 32)
        }
        .buttonBorderShape(.circle)
        .accessibilityLabel(collapsed ? "展开菜单" : "收起菜单")
    }

    private func choice(_ item: VRKMenuItem) -> some View {
        let token = model.epoch
        return Button {
            // A pinch may end after the game has updated which items are enabled.
            guard model.items.contains(where: { $0.id == item.id && $0.enabled }) else { return }
            model.pressMenu(item.id, token: token)
        } label: {
            HStack(spacing: 6) {
                if !item.enabled {
                    Image(systemName: "lock.fill").font(.caption).accessibilityHidden(true)
                }
                Text(verbatim: item.label)
                    .font(.body.weight(.medium))
                    .multilineTextAlignment(.center)
                    .lineLimit(2)
                    .minimumScaleFactor(0.76)
            }
            .frame(maxWidth: .infinity, minHeight: 34)
        }
        .buttonBorderShape(.roundedRectangle(radius: 22))
        .disabled(!item.enabled)
        .accessibilityLabel(Text(verbatim: item.label))
    }

    private var grid: some View {
        let tracks = Array(repeating: GridItem(.flexible(minimum: 0), spacing: 12), count: columns)
        return LazyVGrid(columns: tracks, spacing: 12) {
            ForEach(model.items) { item in
                choice(item).frame(minHeight: 60)
            }
        }.padding(4)
    }

    var body: some View {
        Group {
            if collapsed {
                foldButton.frame(width: 80, height: 80)
            } else if model.items.isEmpty {
                ProgressView().frame(width: 80, height: 80)
            } else if model.items.count == 1, let item = model.items.first {
                HStack(spacing: 12) {
                    choice(item)
                    foldButton
                }
                .padding(12)
                .frame(width: labelWidth <= 14 ? 260 : 396)
            } else {
                VStack(spacing: 8) {
                    HStack(spacing: 12) {
                        Image(systemName: symbol).foregroundStyle(.secondary)
                        Text(verbatim: model.menuTitle.isEmpty ? "菜单" : model.menuTitle)
                            .font(.headline)
                            .lineLimit(1)
                            .minimumScaleFactor(0.8)
                            .accessibilityAddTraits(.isHeader)
                        Spacer(minLength: 4)
                        foldButton
                    }
                    .padding(.leading, 10)
                    if rows > 4 {
                        ScrollView(.vertical) { grid }
                            .frame(height: 306)
                            .scrollIndicators(.visible)
                            .id(model.scene)
                    } else {
                        grid
                    }
                }
                .padding(16)
                .frame(width: columns == 3 ? 566 : 508)
            }
        }
        .controlSize(.regular)
        .onAppear { print("PC_MENU_VISIBLE scene=\(model.scene) items=\(model.items.count)") }
        .onChange(of: model.scene) { _, _ in collapsed = false }
    }
}
