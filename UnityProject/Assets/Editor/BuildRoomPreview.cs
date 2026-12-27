using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SpatialTracking;

public static class BuildRoomPreview
{
    const string Prefabs = "Assets/Bundles/assetbundle/prefabs/";

    static T Asset<T>(string path) where T : Object
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("Cannot load " + path);
        return asset;
    }

    // Older automation must never export a second application.
    public static void Build() => WindowsBuild.Export();
    public static void BuildLesson() => WindowsBuild.Export();

    public static GameObject AddMap(bool adv)
    {
        var map = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(adv ? "Assets/WindowsScenes/Map00ADV.prefab" : Prefabs + "map/00/Map00.prefab"));
        var room = map.AddComponent<VisionRoomLighting>();
        room.lighting = Asset<LightMapDataObject>(Prefabs + "lightmap/00/Map00_LightMapData.asset");
        room.roomShader = Asset<Shader>("Assets/Shader/VisionRoom.shader");
        room.dustShader = Asset<Shader>("Assets/Shader/VisionDust.shader");
        Validate(room, adv ? 97 : 98);
        return map;
    }

    public static VisionRoomOrigin AddCamera(Vector3 anchor)
    {

        // Read the original optical settings without starting either legacy VR stack.
        var rig = Asset<GameObject>("Assets/Resources/prefabs/VRKanojo_CameraRig.prefab");
        var source = rig.GetComponentsInChildren<Camera>(true).Single(c => c.name == "CenterEyeAnchor");
        var origin = new GameObject("Room origin").AddComponent<VisionRoomOrigin>();
        origin.transform.SetPositionAndRotation(anchor, Quaternion.identity);
        var eye = new GameObject(source.name).AddComponent<Camera>();
        eye.transform.SetParent(origin.transform, false);
        eye.tag = "MainCamera";
        eye.CopyFrom(source);
        eye.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        eye.enabled = true;
        origin.eye = eye;
        eye.gameObject.AddComponent<AudioListener>();
        var pose = eye.gameObject.AddComponent<TrackedPoseDriver>();
        pose.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRDevice, TrackedPoseDriver.TrackedPose.Center);
        pose.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;

        var lights = Asset<GameObject>("Assets/Resources/prefabs/MainCameraLights.prefab");
        foreach (var src in lights.GetComponentsInChildren<Light>(true))
        {
            var dst = new GameObject(src.name).AddComponent<Light>();
            dst.transform.SetParent(eye.transform, false);
            dst.transform.localPosition = src.transform.localPosition;
            dst.transform.localRotation = src.transform.localRotation;
            EditorUtility.CopySerialized(src, dst);
        }
        if (eye.GetComponentsInChildren<Light>().Length != 2)
            throw new BuildFailedException("MainCameraLights did not supply both lights");
        return origin;
    }

    static void Validate(VisionRoomLighting room, int count)
    {
        var maps = room.lighting.light;
        if (maps == null || maps.Length != 13 || maps.Any(t => !t))
            throw new BuildFailedException("Incomplete Map00 lightmaps");
        var data = new SerializedObject(room.GetComponent<LightmapPrefab>()).FindProperty("lightmapParameters");
        if (data.arraySize != count) throw new BuildFailedException("Incomplete Map00 renderer table");
        int primary = 0;
        for (int i = 0; i < data.arraySize; i++)
        {
            var entry = data.GetArrayElementAtIndex(i);
            var r = entry.FindPropertyRelative("renderer").objectReferenceValue as MeshRenderer;
            int n = entry.FindPropertyRelative("lightmapIndex").intValue;
            if (!r || n < 0 || n >= maps.Length)
                throw new BuildFailedException($"Invalid Map00 atlas entry {i}");
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            if (!mesh || !mesh.HasVertexAttribute(VertexAttribute.TexCoord0))
                throw new BuildFailedException("Missing UV on " + r.name);
            if (!mesh.HasVertexAttribute(VertexAttribute.TexCoord1)) primary++;
        }
        Debug.Log($"ROOM_VALIDATE maps={maps.Length} uv2={data.arraySize - primary} uv1={primary} position={room.transform.position:F3}");
    }
}
