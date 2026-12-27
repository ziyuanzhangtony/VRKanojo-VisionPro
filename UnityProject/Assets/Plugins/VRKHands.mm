// Hand data is sampled only for the caller's current frame. Unity owns world tracking.
#import <TargetConditionals.h>
#include <string.h>

#define VRK_EXPORT extern "C" __attribute__((visibility("default")))

#if TARGET_OS_VISION && !TARGET_OS_SIMULATOR
#import <ARKit/anchor.h>
#import <ARKit/hand_tracking.h>
#import <ARKit/hand_skeleton.h>
#import <ARKit/skeleton_joint.h>
#import <ARKit/session.h>
#import <dispatch/dispatch.h>
#import <simd/simd.h>
#include <cmath>

namespace {
enum { Waiting = -1, Denied = -2, Unsupported = -3, Failed = -4 };

// Serialize Unity calls with ARKit's asynchronous authorization callbacks.
dispatch_queue_t HandQueue() {
    static dispatch_queue_t queue = dispatch_queue_create("local.vrk.hands", DISPATCH_QUEUE_SERIAL);
    return queue;
}

ar_session_t session;
ar_hand_tracking_provider_t provider;
uint64_t generation;
int state = Failed;

struct Clock {
    double timestamp;
    uint64_t changed;
};
Clock clocks[2];

void StopSession(int result) {
    ++generation; // ignore completion callbacks from an earlier visit
    if (session) {
        ar_session_set_authorization_update_handler(session, nullptr, nullptr);
        if (provider) ar_session_stop(session);
    }
    provider = nullptr;
    session = nullptr;
    clocks[0] = clocks[1] = {};
    state = result;
}

void ApplyAuthorization(uint64_t token, int result) {
    if (token != generation || !session) return;
    if (result < 0) {
        StopSession(result);
        return;
    }
    if (provider) return;
    auto config = ar_hand_tracking_configuration_create();
    provider = ar_hand_tracking_provider_create(config);
    if (!provider) {
        StopSession(Failed);
        return;
    }
    auto providers = ar_data_providers_create();
    ar_data_providers_add_data_provider(providers, provider);
    ar_session_run(session, providers);
    state = 0;
}

int ReadHand(ar_hand_anchor_t anchor, int side, float *out) {
    if (!ar_trackable_anchor_is_tracked(anchor)) return 0;
    auto skeleton = ar_hand_anchor_get_hand_skeleton(anchor);
    if (!skeleton) return 0;

    // get_latest_anchors may repeat the last sample. Never hold a stale gesture.
    Clock &clock = clocks[side];
    double timestamp = ar_anchor_get_timestamp(anchor);
    if (!std::isfinite(timestamp)) return 0;
    uint64_t now = clock_gettime_nsec_np(CLOCK_UPTIME_RAW);
    if (!clock.changed || timestamp != clock.timestamp) clock = {timestamp, now};
    if (now - clock.changed > 150000000ULL) return 0;

    static const ar_hand_skeleton_joint_name_t names[] = {
        ar_hand_skeleton_joint_name_wrist,
        ar_hand_skeleton_joint_name_thumb_tip,
        ar_hand_skeleton_joint_name_index_finger_tip,
        ar_hand_skeleton_joint_name_index_finger_knuckle,
        ar_hand_skeleton_joint_name_middle_finger_tip,
        ar_hand_skeleton_joint_name_little_finger_knuckle
    };
    auto originFromAnchor = ar_anchor_get_origin_from_anchor_transform(anchor);
    bool visible = true;
    for (int i = 0; i < 6; ++i) {
        auto joint = ar_hand_skeleton_get_joint_named(skeleton, names[i]);
        if ((i == 1 || i == 2) && !ar_skeleton_joint_is_tracked(joint)) visible = false;
        auto p = simd_mul(originFromAnchor, ar_skeleton_joint_get_anchor_from_joint_transform(joint).columns[3]);
        if (!std::isfinite(p.x) || !std::isfinite(p.y) || !std::isfinite(p.z)) {
            memset(out, 0, 18 * sizeof(float));
            return 0;
        }
        out[i * 3] = p.x;
        out[i * 3 + 1] = p.y;
        out[i * 3 + 2] = -p.z;
    }
    return (1 | (visible ? 4 : 0)) << side;
}
} // namespace

VRK_EXPORT void VRKHandsStart(void) {
    dispatch_sync(HandQueue(), ^{
        if (session) return;
        if (!ar_hand_tracking_provider_is_supported()) {
            state = Unsupported;
            return;
        }
        const uint64_t token = ++generation;
        state = Waiting;
        session = ar_session_create();
        ar_session_set_authorization_update_handler(session, HandQueue(), ^(ar_authorization_result_t r) {
            if (ar_authorization_result_get_authorization_type(r) == ar_authorization_type_hand_tracking &&
                ar_authorization_result_get_status(r) == ar_authorization_status_denied)
                ApplyAuthorization(token, Denied);
        });
        ar_session_request_authorization(session, ar_authorization_type_hand_tracking,
            ^(ar_authorization_results_t results, ar_error_t error) {
                __block int result = Failed;
                if (!error && results) {
                    ar_authorization_results_enumerate_results(results, ^bool(ar_authorization_result_t r) {
                        if (ar_authorization_result_get_authorization_type(r) != ar_authorization_type_hand_tracking)
                            return true;
                        auto status = ar_authorization_result_get_status(r);
                        if (status == ar_authorization_status_allowed) result = 0;
                        if (status == ar_authorization_status_denied) result = Denied;
                        return false;
                    });
                }
                dispatch_async(HandQueue(), ^{ ApplyAuthorization(token, result); });
            });
    });
}

// 36 floats, two sets of six joints in Unity tracking space. Zero all lost samples.
VRK_EXPORT int VRKHandsRead(float *buffer) {
    if (!buffer) return Failed;
    memset(buffer, 0, 36 * sizeof(float));
    __block int result = 0;
    dispatch_sync(HandQueue(), ^{
        if (state < 0 || !provider) { result = state; return; }
        auto status = ar_data_provider_get_state(provider);
        if (status == ar_data_provider_state_stopped) { StopSession(Failed); result = Failed; return; }
        if (status != ar_data_provider_state_running) return;
        auto left = ar_hand_anchor_create();
        auto right = ar_hand_anchor_create();
        if (ar_hand_tracking_provider_get_latest_anchors(provider, left, right))
            result = ReadHand(left, 0, buffer) | ReadHand(right, 1, buffer + 18);
    });
    return result;
}

VRK_EXPORT void VRKHandsStop(void) {
    dispatch_sync(HandQueue(), ^{ StopSession(Failed); });
}

#else
VRK_EXPORT void VRKHandsStart(void) {}
VRK_EXPORT int VRKHandsRead(float *buffer) {
    if (buffer) memset(buffer, 0, 36 * sizeof(float));
    return -3;
}
VRK_EXPORT void VRKHandsStop(void) {}
#endif
