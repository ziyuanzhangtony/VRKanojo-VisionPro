using System;
using UnityEngine;
using UnityEngine.XR;

// The system can deliver a floor-relative or device-relative pose. Align
// the first tracked eye, then let the TrackedPoseDriver supply 1:1 motion.
[DefaultExecutionOrder(100)]
public sealed class VisionRoomOrigin : MonoBehaviour
{
    public Camera eye;
    public bool lesson;
    public Transform panel;
    Vector3 startPosition;
    Quaternion startRotation;
    int view;
    bool aligned;

#if UNITY_VISIONOS && !UNITY_EDITOR
    // The Metal compositor needs a tracked device anchor for every frame.
    // A scene camera is replaced at every transition. Keep its AR session alive.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void StartDeviceTracking()
    {
        if (UnityEngine.XR.VisionOS.VisionOS.IsSimulator()) return;

        UnityEngine.XR.ARFoundation.ARSession.stateChanged += change =>
            UnityEngine.Debug.Log($"ROOM_AR state={change.state}");
        var root = new GameObject("Vision Pro AR Session");
        DontDestroyOnLoad(root);
        root.AddComponent<UnityEngine.XR.ARFoundation.ARSession>();
    }
#endif

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        int.TryParse(Environment.GetEnvironmentVariable("VRK_ROOM_VIEW"), out int preset);
        SelectView(preset);
    }

    void SelectView(int preset)
    {
        view = preset >= 1 && preset <= 3 ? preset : 1;
        aligned = false;
        Align(Vector3.zero, 0);
    }

    void Align(Vector3 local, float yaw)
    {
        var anchor = startPosition;
        var rotation = startRotation;
        if (lesson)
        {
            if (view == 2)
            {
                anchor = new Vector3(.12f, 1.30f, -1.93f);
                rotation = Quaternion.Euler(0, 18f, 0);
            }
            else if (view == 3)
            {
                anchor = new Vector3(.48f, 1.115f, -1.616f);
                rotation = Quaternion.Euler(0, 8f, 0);
            }
            // Keep the selection panel stable in the room during a gesture.
            if (panel) panel.SetPositionAndRotation(anchor, rotation);
        }
        else if (view == 2)
        {
            anchor = new Vector3(0.78f, 1.22f, -2.14f);
            rotation = Quaternion.Euler(0, -19f, 0);
        }
        else if (view == 3)
        {
            anchor = new Vector3(1.0f, 1.4f, -1.35f);
            rotation = Quaternion.Euler(0, -86f, 0);
        }
        rotation *= Quaternion.Euler(0, -yaw, 0);
        transform.SetPositionAndRotation(anchor - rotation * local, rotation);
    }

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectView(1);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectView(2);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectView(3);
        if (Input.GetKeyDown(KeyCode.R)) aligned = false;
        if (aligned || !XRSettings.isDeviceActive) return;
        var device = InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
        if (!device.isValid) device = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        if (!device.isValid || (device.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && !tracked))
            return;
        var local = eye.transform.localPosition;
        float yaw = eye.transform.localEulerAngles.y;
        Align(local, yaw);
        aligned = true;
        UnityEngine.Debug.Log($"ROOM_XR view={view} eye={eye.transform.position:F3} pose={local:F3} yaw={yaw:F1}");
    }
}
