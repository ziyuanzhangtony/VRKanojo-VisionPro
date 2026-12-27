// SwiftUI and Compositor Services produce these events on a different thread
// from the Unity player. No callbacks or retained objects cross this boundary.
#include <mutex>
#include <cstring>
#include <cmath>
#include <climits>
#include <string>
#include <cstdio>
#define VRK_API extern "C" __attribute__((visibility("default")))

namespace {
std::mutex gate;
int ui[5] = {}, epoch = 0, touch = 0;
bool visible = false;
constexpr int menuFlag = 8;
std::string menu;
bool inMenu() { return (ui[3] & menuFlag) != 0; }
bool available(int code) {
    if (code < 100 || code > 299) return false;
    char key[8];
    std::snprintf(key, sizeof(key), "\n%d\t1\t", code);
    return menu.find(key) != std::string::npos;
}
struct Event {
    int code, phase, hands, id;
    float ox, oy, oz, dx, dy, dz, amount;
};
constexpr int capacity = 64;
Event queue[capacity], live[3]; // one slider, up to two spatial pointers
int head = 0, count = 0;

bool same(const Event &a, const Event &b) { return a.code == b.code && a.id == b.id; }
void append(const Event &e) { queue[(head + count++) % capacity] = e; }
void nextEpoch() {
    epoch = epoch == INT_MAX ? 1 : epoch + 1;
    head = count = touch = 0;
    for (auto &e : live) e = {};
}
void enqueue(const Event &e) {
    // Drag samples are absolute offsets from the initial pinch. Preserve edges.
    if (e.phase == 2 && count) {
        auto &tail = queue[(head + count - 1) % capacity];
        if (tail.phase == 2 && same(tail, e)) { tail = e; return; }
    }
    if (count == capacity) {
        // Discard the burst and cancel any gesture the player has already seen.
        head = count = touch = 0;
        for (auto active : live) if (active.phase) {
            active.phase = 4;
            append(active);
        }
        if (e.phase > 1) return;
    }
    append(e);
}
}

VRK_API void VRKUISet(int scene, int page, int speed, int flags, int tracking) {
    std::lock_guard<std::mutex> lock(gate);
    if (scene != ui[0] || page != ui[1] || inMenu()) {
        nextEpoch();
        menu.clear();
    }
    ui[0] = scene; ui[1] = page; ui[2] = speed; ui[3] = flags & ~menuFlag; ui[4] = tracking;
}

VRK_API void VRKMenuSet(int scene, int page, const char *manifest) {
    if (!scene || !manifest || !*manifest) {
        VRKUISet(0, 0, 0, 0, 0);
        return;
    }
    std::lock_guard<std::mutex> lock(gate);
    if (inMenu() && scene == ui[0] && page == ui[1] && menu == manifest) return;
    nextEpoch();
    menu = manifest;
    ui[0] = scene; ui[1] = page; ui[2] = 0; ui[3] = menuFlag; ui[4] = 0;
}

VRK_API int VRKMenuCopy(int token, char *out, int size) {
    std::lock_guard<std::mutex> lock(gate);
    if (!inMenu() || token != epoch || !out || size <= 0 ||
        menu.size() >= static_cast<std::size_t>(size)) return 0;
    std::memcpy(out, menu.c_str(), menu.size() + 1);
    return static_cast<int>(menu.size());
}

VRK_API int VRKUIStatus(int *out5) {
    std::lock_guard<std::mutex> lock(gate);
    if (out5) std::memcpy(out5, ui, sizeof(ui));
    return epoch;
}

VRK_API void VRKUIVisible(int shown) {
    std::lock_guard<std::mutex> lock(gate);
    if (visible == (shown != 0)) return;
    visible = shown != 0;
    touch = 0;
    // Remove events from the retiring path without dropping other button taps.
    const int retired = visible ? -1 : 9;
    int keep = 0;
    for (int i = 0; i < count; ++i) {
        const Event e = queue[(head + i) % capacity];
        if (e.code != retired) queue[(head + keep++) % capacity] = e;
    }
    count = keep;
    for (auto e : live) if (e.phase && e.code == retired) {
        e.phase = 4;
        enqueue(e);
    }
}

VRK_API void VRKUITouch(int token, int hands) {
    std::lock_guard<std::mutex> lock(gate);
    if (ui[0] && token == epoch) touch = hands & 3;
}

VRK_API int VRKUIState(void) {
    std::lock_guard<std::mutex> lock(gate);
    return touch | (visible ? 4 : 0);
}

VRK_API void VRKUICommand(int token, int code, int phase, float amount) {
    std::lock_guard<std::mutex> lock(gate);
    if (!ui[0] || token != epoch || !std::isfinite(amount)) return;
    if (inMenu()) {
        if (phase != 0 || !available(code)) return;
    } else {
        if (code < 0 || code > 9) return;
        if (code == 9 ? (phase < 1 || phase > 4) : phase != 0) return;
    }
    enqueue({code, phase, touch, 0, 0, 0, 0, 0, 0, 0, amount});
}

VRK_API void VRKUIRay(int id, int phase, int hands, float ox, float oy, float oz,
                     float dx, float dy, float dz, float y) {
    std::lock_guard<std::mutex> lock(gate);
    if (!ui[0] || inMenu() || visible || phase < 1 || phase > 4) return;
    if (!std::isfinite(ox + oy + oz + dx + dy + dz + y)) return;
    enqueue({-1, phase, hands & 3, id, ox, oy, oz, dx, dy, dz, y});
}

VRK_API int VRKUIPop(float *out11) {
    std::lock_guard<std::mutex> lock(gate);
    if (!out11 || !count || !ui[0]) return 0;
    const Event e = queue[head];
    head = (head + 1) % capacity;
    --count;
    if (e.phase) {
        for (auto &p : live) if (p.phase && same(e, p)) p = {};
        if (e.phase <= 2) for (auto &p : live) if (!p.phase) { p = e; break; }
    }
    out11[0] = e.code; out11[1] = e.phase; out11[2] = e.hands; out11[3] = e.id;
    out11[4] = e.ox; out11[5] = e.oy; out11[6] = e.oz;
    out11[7] = e.dx; out11[8] = e.dy; out11[9] = e.dz; out11[10] = e.amount;
    return 1;
}
