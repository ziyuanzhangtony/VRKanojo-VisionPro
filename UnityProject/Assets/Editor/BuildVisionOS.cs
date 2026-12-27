using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildVisionOS
{
    [MenuItem("VRKanojo/Build VR Kanojo 2018 VisionPro")]
    public static void Build() => WindowsBuild.Export();

    public static string Export(string[] scenes, string folder, string product, string identifier = null)
    {
        if (scenes.Length == 0 || scenes.Any(s => !AssetDatabase.LoadAssetAtPath<SceneAsset>(s)))
            throw new BuildFailedException("Invalid scene list: " + string.Join(", ", scenes));
        var sdk = (Environment.GetEnvironmentVariable("VRK_SDK") ?? "simulator").Trim().ToLowerInvariant();
        if (sdk != "device" && sdk != "simulator")
            throw new BuildFailedException("VRK_SDK must be simulator or device");
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.VisionOS, BuildTarget.VisionOS))
            throw new BuildFailedException("Failed to switch to visionOS");

        var target = NamedBuildTarget.VisionOS;
        var oldName = PlayerSettings.productName;
        var oldCompany = PlayerSettings.companyName;
        var oldSdk = PlayerSettings.VisionOS.sdkVersion;
        var oldId = PlayerSettings.GetApplicationIdentifier(target);
        var oldBackend = PlayerSettings.GetScriptingBackend(target);
        try
        {
            PlayerSettings.productName = product;
            PlayerSettings.companyName = "Hermes";
            if (identifier != null) PlayerSettings.SetApplicationIdentifier(target, identifier);
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            PlayerSettings.VisionOS.sdkVersion = sdk == "device" ? VisionOSSdkVersion.Device : VisionOSSdkVersion.Simulator;
            Directory.CreateDirectory("Builds");
            string path = Path.Combine("Builds", folder + (sdk == "device" ? "-Device" : ""));
            Debug.Log($"VISIONOS_EXPORT sdk={sdk} path={path} scenes={string.Join(",", scenes)}");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = BuildTarget.VisionOS,
                options = BuildOptions.None
            });
            foreach (var step in report.steps)
                foreach (var msg in step.messages)
                    if (msg.type == LogType.Error || msg.type == LogType.Exception || msg.type == LogType.Assert)
                        Debug.Log("STEPMSG[" + step.name + "][" + msg.type + "]: " + msg.content);
            Debug.Log("BUILD_RESULT=" + report.summary.result + " errors=" + report.summary.totalErrors);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("visionOS export failed. See STEPMSG above.");
            FixBuildState(Path.Combine(path, "Unity-VisionOS.xcodeproj", "project.pbxproj"));
            return path;
        }
        finally
        {
            PlayerSettings.productName = oldName;
            PlayerSettings.companyName = oldCompany;
            PlayerSettings.VisionOS.sdkVersion = oldSdk;
            if (identifier != null) PlayerSettings.SetApplicationIdentifier(target, oldId);
            PlayerSettings.SetScriptingBackend(target, oldBackend);
        }
    }

    // Xcode executes both links in the same directory. On macOS, -F may replace
    // the directory itself, so each link needs an explicit destination filename.
    internal static void FixBuildState(string projectFile)
    {
        string original = File.ReadAllText(projectFile);
        string updated = original;
        const string state = "$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate";
        foreach (var name in new[] { "Il2CppOutputProject", "Libraries" })
        {
            string source = "\\\"$PROJECT_DIR/" + name + "\\\" ";
            string before = "ln -sF " + source + "\\\"" + state + "\\\"";
            string after = "ln -sfn " + source + "\\\"" + state + "/" + name + "\\\"";
            updated = updated.Replace(before, after);
            if (!updated.Contains(after))
                throw new BuildFailedException("Unexpected GameAssembly link for " + name + ". Check " + projectFile);
        }
        if (updated != original) File.WriteAllText(projectFile, updated);
        Debug.Log("VISIONOS_BUILDSTATE=" + (updated == original ? "verified" : "patched"));
    }
}

// AR Foundation adds editor-only simulation settings to every target's
// preload list. In a visionOS player the corresponding Editor type is absent.
public sealed class VisionOSPreloadFilter : IPreprocessBuildWithReport
{
    public int callbackOrder => 100;
    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.VisionOS) return;
        var items = PlayerSettings.GetPreloadedAssets();
        var runtime = items.Where(o => !(o is UnityEditor.XR.Simulation.XRSimulationSettings)).ToArray();
        if (runtime.Length == items.Length) return;
        PlayerSettings.SetPreloadedAssets(runtime);
        Debug.Log("VISIONOS_PRELOAD skipped XRSimulationSettings");
    }
}
