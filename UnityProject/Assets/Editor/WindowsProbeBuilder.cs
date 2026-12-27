using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// Simulator builds alone carry the opt-in deserialization probe.
public sealed class WindowsProbeBuilder : IProcessSceneWithReport
{
    public int callbackOrder => -200;
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report==null || System.Environment.GetEnvironmentVariable("VRK_SDK")!="simulator" ||
            !(scene.path.StartsWith("Assets/WindowsScenes/") || scene.path.StartsWith("Assets/WindowsPlayer/"))) return;
        var root=new GameObject("Scene load test");
        if(root.scene!=scene) SceneManager.MoveGameObjectToScene(root,scene);
        root.AddComponent<WindowsProbe>();

        root.transform.SetAsFirstSibling();
    }
}
