using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildVisionOSTest
{
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Directory.CreateDirectory("Assets/Scene");
        EditorSceneManager.SaveScene(scene, "Assets/Scene/TestVisionOS.unity");
        AssetDatabase.SaveAssets();
        PlayerSettings.productName = "VR Kanojo Vision Pro";
        PlayerSettings.companyName = "Hermes";
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.VisionOS, ScriptingImplementation.IL2CPP);
        Directory.CreateDirectory("Builds");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scene/TestVisionOS.unity" },
            locationPathName = "Builds/VisionOSTest",
            target = BuildTarget.VisionOS,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("TEST_BUILD_RESULT=" + report.summary.result + " errors=" + report.summary.totalErrors);
    }
}
